using System;
using System.Windows.Forms;
using MySql.Data.MySqlClient;
using MyDictionary = System.Collections.Generic.Dictionary<string, string>;

namespace EmployeeManagement
{
    using EmployeeManagementApplicationSetting;
    using FFmpeg.AutoGen;
    using Neurotec.Biometrics;
    using Neurotec.Biometrics.Client;
    using System.Collections.Generic;
    using System.ComponentModel;
    using System.Data;
    using System.Drawing;
    using System.Drawing.Imaging;
    using System.Globalization;
    using System.IO;
    using System.Linq;
    using System.Threading;
    using WebEye.Controls.WinForms.StreamPlayerControl;

    public partial class EmployeeManagement : Form
    {
        private string imageDir = "";
        private string connectionString = "";
        private MySqlConnection connection;
        private MySqlDataAdapter mySqlDataAdapter;

        //Entering the ID manual
        private bool manualMode = false;

        private string cameraAddress = "";

        private bool isDisplayTime = false;

        private bool consoleEnable = false;

        string backgroundImageDir = Directory.GetCurrentDirectory() + "\\background.jpg";
        Bitmap backImage;


        //Prevent double scan in the very short time
        private Dictionary<string, DateTime> scaningState;
        private double minTimeBetweenScanSteps = 3600; //second


        // Enabled in Play button, auto retry in connection failed
        private bool cameraStatus = true;

        private NBiometricClient _biometricClient;
        private IdentifyFace _identifyFace;
        private Timer _videoSizeTimer;
        private bool _running = false;
        private Thread _decodeThread;
        private int _videoWidth = 0;
        private int _videoHeight = 0;
        const int TARGET_W = 1280;
        const int TARGET_H = 720;
        private bool _identifyStart = false;

        public EmployeeManagement()
        {
            InitializeComponent();
            this.AutoScaleMode = AutoScaleMode.None;
            InitFFmpeg();

            //Prevent double scan in the very short time
            scaningState = new Dictionary<string, DateTime>();

            // Read config from file
            Configuration config = new Configuration();
            MyDictionary dictRead = config.loadDictionaryFromFile();

            // Update camera URL, SQL connection string,...
            populateFormIntialValue(dictRead);

            // Config file not exist
            if (cameraAddress == "" || connectionString == "" || imageDir == "")
            {
                getValueFromSettingForm();
            }

            // Display time
            lblTime0.Visible = lblTime.Visible = isDisplayTime;

            //SQL connection
            connection = new MySqlConnection(connectionString);

            //Automatic start camera
            //playCamera();
            //ffmpegPlayCamera();

            //Employee Image
            picBoxEmployee.SizeMode = PictureBoxSizeMode.StretchImage;

            //Background Image
            backgroundImage.SizeMode = PictureBoxSizeMode.StretchImage;
            backgroundImage.Visible = true;

            try
            {
                backImage = new Bitmap(backgroundImageDir);
                backgroundImage.Image = (Image)backImage;
            }
            catch
            {
                Console.WriteLine("Background image not found: " + backgroundImageDir);
            }

            // Warning forgot checkin
            txtWarning.Visible = false;
            txtWarning.TextAlign = HorizontalAlignment.Center;
            txtWarning.AppendText(Environment.NewLine); txtWarning.AppendText(Environment.NewLine); txtWarning.AppendText(Environment.NewLine);
            txtWarning.AppendText("BẠN CHƯA QUẸT THẺ LÚC VÀO");
            txtWarning.AppendText(Environment.NewLine);
            txtWarning.AppendText("Vui lòng liên hệ P.HCQT để được hướng dẫn.");

            //Console
            txtConsole.Visible = consoleEnable;

            //Checkin status
            lblCheckinStatus.TextAlign = HorizontalAlignment.Center;

            // Biometric
            _biometricClient = new NBiometricClient { BiometricTypes = NBiometricType.Face, UseDeviceManager = true, FacesCheckIcaoCompliance = false };

            // Open template
            string baseDir = Directory.GetCurrentDirectory();
            string templateFolder = baseDir + "templates";
            _identifyFace = new IdentifyFace() { BiometricClient = _biometricClient, EmpManagement = this };
            var folderPath = @"./../../Templates/";
            _identifyFace.OpenTemplates(folderPath);
            _identifyFace.Enroll();

            //InitFFmpeg();
            ffmpegPlayCamera();
        }

        void populateFormIntialValue(MyDictionary dict)
        {
            if (dict.ContainsKey("url") && dict["url"] != "")
            {
                cameraAddress = dict["url"];
            }
            if (dict.ContainsKey("connectstring") && dict["connectstring"] != "")
            {
                connectionString = dict["connectstring"];
            }
            if (dict.ContainsKey("imagedir") && dict["imagedir"] != "")
            {
                imageDir = dict["imagedir"];
            }
            if (dict.ContainsKey("displaytime") && dict["displaytime"] != "")
            {
                isDisplayTime = dict["displaytime"].Contains("rue");
            }
            if (dict.ContainsKey("mintimescan") && dict["mintimescan"] != "")
            {
                minTimeBetweenScanSteps = Int32.Parse(dict["mintimescan"]);
            }
            if (dict.ContainsKey("consoleEnable") && dict["consoleEnable"] != "")
            {
                consoleEnable = dict["consoleEnable"].Contains("rue");
            }
        }

        void getValueFromSettingForm()
        {
            var appSetting = new AppSetting();
            appSetting.ShowDialog();

            //Collect Data
            if (appSetting.isOKButtonClicked)
            {
                cameraAddress = appSetting.cameraUrl;
                imageDir = appSetting.imageDir;
                connectionString = appSetting.connectionString;
                connection = new MySqlConnection(connectionString);
                isDisplayTime = appSetting.isDisplayTime;
                minTimeBetweenScanSteps = appSetting.minTimeBetweenScanSteps;
                consoleEnable = appSetting.consoleEnabled;
                txtConsole.Visible = consoleEnable;
                Console.WriteLine("Setting done");
            }
            else
            {
                Console.WriteLine("Setting Terminated");
            }
        }

        DateTime _lastKeystroke = new DateTime(0);
        List<char> _barcode = new List<char>(10);
        private void Form1_KeyPress(object sender, KeyPressEventArgs e)
        {
            return; // Skipp processing

            // check timing (keystrokes within 100 ms)
            TimeSpan elapsed = (DateTime.Now - _lastKeystroke);

            if (!manualMode)
            {
                if (elapsed.TotalMilliseconds > 150)
                    _barcode.Clear();
            }

            if (manualMode && e.KeyChar == Convert.ToChar(Keys.Back))
            {
                if (_barcode.Count > 0)
                {
                    _barcode.RemoveAt(_barcode.Count - 1);
                    string msg = new String(_barcode.ToArray());
                    lblId.Text = msg;
                }
                return;
            }

            if (e.KeyChar != 13)
            {
                if (_barcode.Count < 6)
                {
                    _barcode.Add(e.KeyChar);
                }
                _lastKeystroke = DateTime.Now;

                if (manualMode)
                {
                    string msg = new String(_barcode.ToArray());
                    lblId.Text = msg;
                }

                if (_barcode.Count == 1)
                {
                    lblName.Text = txtRole.Text = lblTime.Text = lblCheckinStatus.Text = lblCheckInOutStatus.Text = "";
                    picBoxEmployee.Image = null;
                    txtWarning.Visible = false;
                }
            }
            else if (e.KeyChar == 13 && _barcode.Count > 0) //MAIN EVENT
            {
                string empId = new String(_barcode.ToArray());
                //MessageBox.Show(msg);
                lblId.Text = empId;
                _barcode.Clear();

                // Check if the ID is valid: contains number
                int tmp;
                empId = "100003";
                if (!Int32.TryParse(empId, out tmp))
                {
                    Console.WriteLine("Invalid ID: " + empId);
                    string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Mã nhân viên chưa đúng: " + empId;
                    txtConsole.Text += "\n" + errorLine;
                    lblCheckInOutStatus.Text = errorLine;
                    lblId.Text = "";
                    return;
                }

                // Employee exist or not
                EmployeeData empData = getEmployeeDataIfExist(empId);
                if (!empData.exist)
                {
                    lblId.Text = lblName.Text = txtRole.Text = lblTime.Text = lblCheckinStatus.Text = "";
                    picBoxEmployee.Image = null;
                    txtWarning.Visible = false;
                    string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Nhân viên không tồn tại: " + empId;
                    txtConsole.Text += "\n" + errorLine;
                    lblCheckInOutStatus.Text = errorLine;
                    Console.WriteLine("Employee does not exist: " + empId);
                    return;
                }

                // Check recent activities
                if (scaningState.ContainsKey(empId))
                {
                    DateTime last = scaningState[empId];
                    DateTime now = DateTime.Now;
                    double timeDiff = (now - last).TotalSeconds;
                    Console.WriteLine("TimeDiff for " + empId + ": " + timeDiff.ToString());

                    if (timeDiff < minTimeBetweenScanSteps)
                    {
                        int remain = (int)(minTimeBetweenScanSteps - timeDiff);
                        Console.WriteLine("Duplicated activities");
                        lblId.Text = "Đã thực hiện!";
                        lblName.Text = "Vui lòng đợi: " + remain.ToString() + " giây!";
                        return;
                    }
                    else
                    {
                        Console.WriteLine("Remove key from activities");
                        scaningState.Remove(empId);
                    }
                }

                // Save activities timestamp
                scaningState[empId] = DateTime.Now;

                // Actual event to update GUI and DB
                string absImageDir = captureCamera();
                try
                {
                    updateTimeInOut(empId, absImageDir);
                    displayNameAndImage(empData);
                    displayTime();
                }
                catch (Exception ex)
                {
                    Console.WriteLine("Exception when updating the checkin/out: " + ex.Message);
                    string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Exception when updating the checkin/out!: " + ex.Message;
                    txtConsole.Text += "\n" + errorLine;
                    lblCheckInOutStatus.Text = errorLine;
                }
            }
        }

        void displayTime()
        {
            DateTime now = DateTime.Now;
            string timeStamp = now.ToString("yyyy-MM-dd HH:mm:ss");
            lblTime.Text = timeStamp;
        }

        string captureCamera()
        {
            string filename = "";
            try
            {
                string now = DateTime.Now.ToString("-yyyy-MM-ddTHH-mm-ss");
                filename = imageDir +"\\"+ lblId.Text + now + ".bmp";
                Console.WriteLine("Captured: " + filename);
                streamPlayerControl1.GetCurrentFrame().Save(filename);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to capture Camera");
            }
            return filename;
        }

        private EmployeeData getEmployeeDataIfExist(string id)
        {
            EmployeeData retData =  new EmployeeData();
            try
            {
                if (this.OpenConnection() == true)
                {
                    MySqlDataReader reader = null;
                    string selectCmd = "SELECT tab1.last_name, tab1.first_name, tab2.name ";
                    selectCmd += "FROM employees AS tab1 ";
                    selectCmd += "INNER JOIN bophan AS tab2 ON (tab1.bophan_id = tab2.id) "; // join the Department table
                    selectCmd += "WHERE tab1.emp_no='" + id + "';";

                    MySqlCommand command = new MySqlCommand(selectCmd, connection);
                    reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        while (reader.Read())
                        {
                            retData.empId = id;
                            retData.lastName = reader["last_name"].ToString();
                            retData.firstName = reader["first_name"].ToString();
                            retData.deptStr = reader["name"].ToString(); // Department
                            retData.exist = true;
                        }
                        reader.Close();
                    }
                    else
                    {
                        Console.WriteLine("Seems the employee does not exist");
                        retData.exist = false;
                    }

                    this.CloseConnection();
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("Failed to get the employee data: " + ex.ToString());
                this.CloseConnection();
            }

            retData.dump();
            return retData;
        }

        private void displayNameAndImage(EmployeeData empData)
        {
            lblId.Text = empData.empId;
            lblName.Text = empData.getEmployeeName();
            txtRole.Text = empData.deptStr;

            if (lblName.Text != "")
            {
                updateImage(empData.empId);
            }
            else
            {
                picBoxEmployee.Image = null;
            }
        }

        private void updateImage(string id)
        {
            string baseDir = Directory.GetCurrentDirectory();
            string absImageFile = imageFileSearchById(baseDir + "/Images", id);
            if (absImageFile == "")
            {
                picBoxEmployee.Image = null;
                return;
            }

            try
            {
                Bitmap image = new Bitmap(absImageFile);
                picBoxEmployee.Image = (Image)image;
            }
            catch
            {
                Console.WriteLine("Image file error");
                string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Image file error!";
                txtConsole.Text += "\n" + errorLine;
                lblCheckInOutStatus.Text = errorLine;
                picBoxEmployee.Image = null;
            }
        }

        string imageFileSearchById(string dir, string id)
        {
            string fileName = "";
            try
            {
                //foreach (string subDir in Directory.GetDirectories(dir))
                {
                    foreach (string f in Directory.GetFiles(dir))
                    {
                        if (f.Contains(id))
                        {
                            Console.WriteLine(f);
                            fileName = f;
                            break;
                        }
                    }
                    //imageFileSearchById(subDir, id);
                }
            }
            catch (System.Exception e)
            {
                Console.WriteLine("Exception: " + e.Message);
            }
            return fileName;
        }

        private bool isRowExist(string id, string date)
        {
            try
            {
                if (this.OpenConnection() == true)
                {
                    MySqlDataReader reader = null;
                    string selectCmd = "select emp_no from checkin where emp_no='"+id+"' and date='" + date + "' and checkout is NULL;";

                    MySqlCommand command = new MySqlCommand(selectCmd, connection);
                    reader = command.ExecuteReader();

                    if (reader.HasRows)
                    {
                        CloseConnection();
                        return true;
                    }
                    else
                    {
                        CloseConnection();
                        return false;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message);
            }
            CloseConnection();
            return false;
        }

 
        private void updateTimeInOut(string id, string imagePath2DB)
        {
            DateTime now = DateTime.Now;
            string timeStamp = now.ToString("yyyy-MM-dd HH:mm:ss");
            string date = now.ToString("yyyy-MM-dd");
            TimeSpan nowTimeSpan = now.TimeOfDay;
            TimeSpan timeSpanLimitForCheckin = TimeSpan.Parse("14:00"); // 14h:00m
            bool rowExist = isRowExist(id, date);

            if (this.OpenConnection() == true)
            {
                MySqlCommand cmd = new MySqlCommand();

                if (rowExist)
                {
                    // Check out
                    if (imagePath2DB == "")
                    {
                        cmd.CommandText = "update checkin set checkout='"+ timeStamp + "' where emp_no='" + id + "' and date='" + date + "' and checkout is NULL;";
                    }
                    else
                    {
                        cmd.CommandText = "update checkin set checkout='"+ timeStamp + "',pic2='" + imagePath2DB + "' where emp_no='" + id + "' and date='" + date + "' and checkout is NULL;";
                    }
                    lblCheckinStatus.Text = "XIN CẢM ƠN!";
                    Console.WriteLine("Line exist: " + cmd.CommandText);
                }
                else if(nowTimeSpan > timeSpanLimitForCheckin)
                {
                    txtWarning.Visible = true;
                    Console.WriteLine("Line not exist, forgot to checkin, contact HR admin");
                    this.CloseConnection();
                    return;
                }
                else
                {
                    //Check in
                    if (imagePath2DB == "")
                    {
                        cmd.CommandText = "insert into checkin (`emp_no`, `date`, `checkin`) values ( '" + id + "', '" + date + "', '" + timeStamp + "');";
                    }
                    else
                    {
                        cmd.CommandText = "insert into checkin (`emp_no`, `date`, `checkin`, `pic1`) values ( '" + id + "', '" + date + "', '" + timeStamp + "', '" + imagePath2DB + "' );";
                    }
                    lblCheckinStatus.Text = "XIN CHÀO";
                    lblCheckinStatus.AppendText(Environment.NewLine);
                    lblCheckinStatus.AppendText("Chúc bạn một ngày vui vẻ!");
                    Console.WriteLine("Line NOT exist: " + cmd.CommandText);
                }

                cmd.Connection = connection;

                cmd.ExecuteNonQuery();
                this.CloseConnection();
            }
        }


        private void settingToolStripMenuItem_Click(object sender, EventArgs e)
        {
            getValueFromSettingForm();

            lblTime0.Visible = lblTime.Visible = isDisplayTime;
        }

        private void playButton_Click(object sender, EventArgs e)
        {
            cameraStatus = true;
            playCamera();
        }

        void playCamera()
        {
            if (cameraAddress == "" || imageDir == "")
            {
                MessageBox.Show("Please select camera!");
                return;
            }

            var uri = new Uri(cameraAddress);
            if (streamPlayerControl1.IsPlaying == false)
            {
                streamPlayerControl1.StartPlay(uri, TimeSpan.FromSeconds(5), RtspTransport.Udp, RtspFlags.None);
                lblCamStatus.Text = "Connecting...";
                streamPlayerControl1.Visible = false;

                //_videoSizeTimer = new Timer();
                //_videoSizeTimer.Interval = 200; // ms
                //_videoSizeTimer.Tick += CheckVideoSize;
                //_videoSizeTimer.Start();
            }
        }

        private void CheckVideoSize(object sender, EventArgs e)
        {
            var size = streamPlayerControl1.VideoSize;

            if (size.Width > 0 && size.Height > 0)
            {
                //_videoSizeTimer.Stop();
                ResizePlayer(size.Width, size.Height);
                streamPlayerControl1.Visible = true;
            }
        }

        private void ResizePlayer(int width, int height)
        {
            // Calculate aspect
            int nWidth = 1280;
            float ratio = (float)height / width;
            int nHeigh = (int)(nWidth * ratio);

            streamPlayerControl1.Size = new Size(nWidth, nHeigh);
            //this.ClientSize = streamPlayerControl1.Size;
        }

        private void stopButton_Click(object sender, EventArgs e)
        {
            if (streamPlayerControl1.IsPlaying)
            {
                streamPlayerControl1.Stop();
            }
            backgroundImage.Visible = true;
            cameraStatus = false;
        }

        private void UpdateButtons()
        {
            _playButton.Enabled = !streamPlayerControl1.IsPlaying;
            _stopButton.Enabled = streamPlayerControl1.IsPlaying;
            this.ActiveControl = null;
        }

        private void HandleStreamStartedEvent(object sender, EventArgs e)
        {
            UpdateButtons();

            lblCamStatus.Text = "Playing";
            backgroundImage.Visible = false;
        }

        private void HandleStreamFailedEvent(object sender, StreamFailedEventArgs e)
        {
            UpdateButtons();

            lblCamStatus.Text = "Can not connect to camera";
            if (cameraStatus)
            {
                playCamera();
                Console.WriteLine("Stream failed event, trying to reconnect");
            }
            backgroundImage.Visible = true;

            //MessageBox.Show("Can not connect to camera!", "Stream Player Demo", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }

        private void HandleStreamStoppedEvent(object sender, EventArgs e)
        {
            UpdateButtons();

            if (cameraStatus)
            {
                playCamera();
                Console.WriteLine("Stream failed event, trying to reconnect");
            }

            lblCamStatus.Text = "Stopped";
        }


        //open connection to database
        private bool OpenConnection()
        {
            try
            {
                // Try to close
                if(connection.State == ConnectionState.Open)
                {
                    connection.Close();
                }

                // Open new connection
                connection.Open();
                return true;
            }
            catch (MySqlException ex)
            {
                switch (ex.Number)
                {
                    case 0:
                        Console.WriteLine("DBConnect::OpenConnection Cannot connect to server.  Contact administrator");
                        break;

                    case 1045:
                        Console.WriteLine("DBConnect::OpenConnection Invalid username/password, please try again");
                        break;
                }
                string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Can not Open Connection to database!";
                txtConsole.Text += "\n" + errorLine;
                lblCheckInOutStatus.Text = errorLine;
                return false;
            }
        }

        //Close connection
        private bool CloseConnection()
        {
            try
            {
                connection.Close();
                return true;
            }
            catch (MySqlException ex)
            {
                Console.WriteLine("DBConnect::CloseConnection " + ex.Message.ToString());
                return false;
            }
        }

        private void Form1_FormClosed(object sender, FormClosedEventArgs e)
        {
            try
            {
                _running = false;
                _decodeThread?.Join();
                //close connection
                this.CloseConnection();

            }
            catch { }
        }

        private void chkTest_CheckedChanged(object sender, EventArgs e)
        {
            manualMode = chkTest.Checked;
        }

        private void txtConsole_TextChanged(object sender, EventArgs e)
        {
            txtConsole.SelectionStart = txtConsole.Text.Length;
            // scroll it automatically
            txtConsole.ScrollToCaret();
        }

        private async void identifyButton_Click(object sender, EventArgs e)
        {
            //await _identifyFace.IdentifyImage(streamPlayerControl1.GetCurrentFrame());

            //string now = DateTime.Now.ToString("-yyyy-MM-ddTHH-mm-ss");
            //string filename = imageDir + "\\" + lblId.Text + now + ".bmp";
            //Console.WriteLine("Captured: " + filename);
            //streamPlayerControl1.GetCurrentFrame().Save(filename);

            _identifyStart = true;
        }

        public void OnIndentifyDone(NSubject _subject, List<NSubject> _subjects)
        {
            BeginInvoke(new Action(() =>
            {
                // Matching subjects
                foreach (var result in _subject.MatchingResults)
                {
                    listView1.Items.Add(new ListViewItem(new[] { result.Id, result.Score.ToString(CultureInfo.InvariantCulture) }));

                    ShowEmployeeDataToGui(result.Id);
                }
                foreach (var subject in _subjects)
                {
                    bool isMatchingResult = _subject.MatchingResults.Any(result => subject.Id == result.Id);
                    if (!isMatchingResult)
                        listView1.Items.Add(new ListViewItem(new[] { subject.Id, "0" }));
                }
            }
            ));
        }

        private void ShowEmployeeDataToGui(string id)
        {
            // Employee exist or not
            EmployeeData empData = getEmployeeDataIfExist(id);
            if (!empData.exist)
            {
                lblId.Text = lblName.Text = txtRole.Text = lblTime.Text = lblCheckinStatus.Text = "";
                picBoxEmployee.Image = null;
                txtWarning.Visible = false;
                string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Nhân viên không tồn tại: " + id;
                txtConsole.Text += "\n" + errorLine;
                lblCheckInOutStatus.Text = errorLine;
                Console.WriteLine("Employee does not exist: " + id);
                return;
            }

            try
            {
                displayNameAndImage(empData);
            }
            catch (Exception ex)
            {
                Console.WriteLine("Exception when updating the checkin/out: " + ex.Message);
                string errorLine = DateTime.Now.ToString("HH:mm:ss") + ": Exception when updating the checkin/out!: " + ex.Message;
                txtConsole.Text += "\n" + errorLine;
                lblCheckInOutStatus.Text = errorLine;
            }
        }

        private void _clearButton_Click(object sender, EventArgs e)
        {
            listView1.Items.Clear();
            lblId.Text = "";
            lblName.Text = "";
            txtRole.Text = "";
            _txtEmployeeId.Text = "";
            picBoxEmployee.Image = null;
        }

        private async void _btnEroll_Click(object sender, EventArgs e)
        {
            string id = _txtEmployeeId.Text;
            await _identifyFace.ExtractTemplateAsync(id, streamPlayerControl1.GetCurrentFrame());
        }

        static void InitFFmpeg()
        {
            ffmpeg.RootPath = Path.Combine(AppContext.BaseDirectory, "ffmpeg");

            ffmpeg.av_log_set_level(ffmpeg.AV_LOG_ERROR);
            ffmpeg.avformat_network_init();
        }

        unsafe private void DecodeRtsp()
        {
            string url = cameraAddress;

            AVFormatContext* formatCtx = ffmpeg.avformat_alloc_context();

            AVDictionary* options = null;
            ffmpeg.av_dict_set(&options, "rtsp_transport", "udp", 0);
            ffmpeg.av_dict_set(&options, "fflags", "nobuffer", 0);
            ffmpeg.av_dict_set(&options, "flags", "low_delay", 0);
            ffmpeg.av_dict_set(&options, "analyzeduration", "0", 0);
            ffmpeg.av_dict_set(&options, "probesize", "32", 0);
            //ffmpeg.av_dict_set(&options, "max_delay", "500000", 0);
            //ffmpeg.av_dict_set(&options, "reorder_queue_size", "0", 0);
            //ffmpeg.av_dict_set(&options, "stimeout", "5000000", 0);

            //ffmpeg.av_dict_set(&options, "rtsp_transport", "tcp", 0);
            //ffmpeg.av_dict_set(&options, "stimeout", "5000000", 0);
            //ffmpeg.av_dict_set(&options, "max_delay", "500000", 0);

            if (ffmpeg.avformat_open_input(&formatCtx, url, null, &options) != 0)
            {
                throw new ApplicationException("Cannot open RTSP stream");
            }

            ffmpeg.avformat_find_stream_info(formatCtx, null);

            int videoStreamIndex = -1;
            for (int i = 0; i < formatCtx->nb_streams; i++)
            {
                if (formatCtx->streams[i]->codecpar->codec_type == AVMediaType.AVMEDIA_TYPE_VIDEO)
                {
                    videoStreamIndex = i;
                    break;
                }
            }

            if (videoStreamIndex < 0) return;

            AVCodecParameters* codecPar = formatCtx->streams[videoStreamIndex]->codecpar;
            AVCodec* codec = ffmpeg.avcodec_find_decoder(codecPar->codec_id);

            AVCodecContext* codecCtx = ffmpeg.avcodec_alloc_context3(codec);
            ffmpeg.avcodec_parameters_to_context(codecCtx, codecPar);

            codecCtx->flags |= ffmpeg.AV_CODEC_FLAG_LOW_DELAY;
            codecCtx->flags2 |= ffmpeg.AV_CODEC_FLAG2_FAST;

            ffmpeg.avcodec_open2(codecCtx, codec, null);

            // Bitstream filter (CRITICAL)
            AVBitStreamFilter* filter = ffmpeg.av_bsf_get_by_name("h264_mp4toannexb");
            AVBSFContext* bsf = null;
            ffmpeg.av_bsf_alloc(filter, &bsf);
            ffmpeg.avcodec_parameters_copy(bsf->par_in, codecPar);
            ffmpeg.av_bsf_init(bsf);

            AVPacket* packet = ffmpeg.av_packet_alloc();
            AVFrame* frame = ffmpeg.av_frame_alloc();

            SwsContext* sws = null;
            int lastW = 0, lastH = 0;
            AVPixelFormat lastFmt = AVPixelFormat.AV_PIX_FMT_NONE;

            //SwsContext* swsCtx = ffmpeg.sws_getContext(
            //    codecCtx->width, codecCtx->height, (AVPixelFormat)frame->format,
            //    codecCtx->width, codecCtx->height, AVPixelFormat.AV_PIX_FMT_RGB24,
            //    (int)SwsFlags.SWS_FAST_BILINEAR,
            //    null, null, null);

            //AVBSFContext* bsfCtx = null;

            //ffmpeg.av_bsf_get_by_name("h264_mp4toannexb", out AVBitStreamFilter* filter);
            //ffmpeg.av_bsf_alloc(filter, &bsfCtx);
            //ffmpeg.avcodec_parameters_copy(bsfCtx->par_in, codecPar);
            //ffmpeg.av_bsf_init(bsfCtx);

            while (_running && ffmpeg.av_read_frame(formatCtx, packet) >= 0)
            {
                if (packet->stream_index != videoStreamIndex)
                {
                    ffmpeg.av_packet_unref(packet);
                    continue;
                }

                ffmpeg.av_bsf_send_packet(bsf, packet);
                ffmpeg.av_packet_unref(packet);

                //int ret = ffmpeg.avcodec_receive_frame(codecCtx, frame);
                //Console.WriteLine($"receive_frame ret = {ret}");

                //while (ffmpeg.avcodec_receive_frame(codecCtx, frame) == 0)
                //{
                //    AVPixelFormat fmtSrc = (AVPixelFormat)frame->format;

                //    if (sws == null ||
                //        frame->width != lastW ||
                //        frame->height != lastH ||
                //        fmtSrc != lastFmt)
                //    {
                //        if (sws != null) ffmpeg.sws_freeContext(sws);

                //        sws = ffmpeg.sws_getContext(
                //            frame->width, frame->height, fmtSrc,
                //            frame->width, frame->height, AVPixelFormat.AV_PIX_FMT_BGR24,
                //             (int)SwsFlags.SWS_FAST_BILINEAR,
                //            null, null, null);

                //        lastW = frame->width;
                //        lastH = frame->height;
                //        lastFmt = fmtSrc;
                //    }

                //    Bitmap bmp = FrameToBitmap(frame, sws);
                //    DisplayBitmap(bmp);
                //}

                while (true)
                {
                    int bsfRet = ffmpeg.av_bsf_receive_packet(bsf, packet);
                    if (bsfRet == ffmpeg.AVERROR(ffmpeg.EAGAIN))
                        break;
                    if (bsfRet < 0)
                        break;

                    int sendRet = ffmpeg.avcodec_send_packet(codecCtx, packet);
                    ffmpeg.av_packet_unref(packet);

                    if (sendRet < 0)
                        break;

                    while (true)
                    {
                        int recvRet = ffmpeg.avcodec_receive_frame(codecCtx, frame);

                        if (recvRet == 0)
                        {
                            Console.WriteLine("✅ FRAME DECODED");
                            ProcessFrame(frame, ref sws, ref lastW, ref lastH, ref lastFmt);
                        }
                        else if (recvRet == ffmpeg.AVERROR(ffmpeg.EAGAIN))
                        {
                            break;
                        }
                        else
                        {
                            break;
                        }
                    }
                }
            }

            ffmpeg.sws_freeContext(sws);
            ffmpeg.av_frame_free(&frame);
            ffmpeg.av_packet_free(&packet);
            ffmpeg.avcodec_free_context(&codecCtx);
            ffmpeg.avformat_close_input(&formatCtx);
        }

        unsafe private void ProcessFrame(AVFrame* frame, ref SwsContext* sws, 
            ref int lastW, ref int lastH, ref AVPixelFormat lastFmt)
        {
            AVPixelFormat fmtSrc = (AVPixelFormat)frame->format;

            if (sws == null ||
                frame->width != lastW ||
                frame->height != lastH ||
                fmtSrc != lastFmt)
            {
                Console.WriteLine("✅ ProcessFrame");
                if (sws != null) ffmpeg.sws_freeContext(sws);

                sws = ffmpeg.sws_getContext(
                    frame->width, frame->height, fmtSrc,
                    TARGET_W, TARGET_H, AVPixelFormat.AV_PIX_FMT_BGR24,
                     (int)SwsFlags.SWS_FAST_BILINEAR,
                    null, null, null);

                lastW = frame->width;
                lastH = frame->height;
                lastFmt = fmtSrc;
            }

            Bitmap bmp = FrameToBitmap(frame, sws);
            if (_identifyStart)
            {
                _identifyStart = false;
                _identifyFace.IdentifyImage(bmp);
            }
            DisplayBitmap(bmp);
        }

        unsafe private Bitmap FrameToBitmap(AVFrame* frame, SwsContext* sws)
        {
            byte_ptrArray4 dst;
            int_array4 linesize;

            ffmpeg.av_image_alloc(
                ref dst,
                ref linesize,
                TARGET_W,
                TARGET_H,
                AVPixelFormat.AV_PIX_FMT_BGR24,
                1);

            ffmpeg.sws_scale(
                sws,
                frame->data,
                frame->linesize,
                0,
                frame->height,
                dst,
                linesize);

            //Bitmap bmp = new Bitmap(
            //    frame->width,
            //    frame->height,
            //    linesize[0],
            //    PixelFormat.Format24bppRgb,
            //    (IntPtr)dst[0]);

            //Bitmap clone = (Bitmap)bmp.Clone();
            //bmp.Dispose();

            //byte* p = dst[0];
            //ffmpeg.av_freep(&p);

            //return clone;

            // Create managed bitmap
            Bitmap managed = new Bitmap(
                TARGET_W,
                TARGET_H,
                PixelFormat.Format24bppRgb);

            BitmapData bmpData = managed.LockBits(
                new Rectangle(0, 0, managed.Width, managed.Height),
                ImageLockMode.WriteOnly,
                managed.PixelFormat);

            Buffer.MemoryCopy(
                dst[0],
                (void*)bmpData.Scan0,
                bmpData.Stride * bmpData.Height,
                linesize[0] * TARGET_H);

            managed.UnlockBits(bmpData);

            // Free FFmpeg memory AFTER copy
            byte* p = dst[0];
            ffmpeg.av_freep(&p);

            return managed;
        }

        private void DisplayBitmap(Bitmap bmp)
        {
            BeginInvoke(new Action(() =>
            {
                // Resize only if resolution changed
                if (bmp.Width != _videoWidth || bmp.Height != _videoHeight)
                {
                    //_videoWidth = bmp.Width;
                    _videoWidth = 1280;
                    float ratio = (float)bmp.Height / bmp.Width;
                    _videoHeight = (int)(_videoWidth * ratio);

                    pictureBox1.SizeMode = PictureBoxSizeMode.Normal;
                    pictureBox1.Width = _videoWidth;
                    pictureBox1.Height = _videoHeight;

                    // Optional: resize the Form as well
                    //ClientSize = new Size(
                    //    pictureBox1.Width,
                    //    pictureBox1.Height);
                }

                pictureBox1.Image?.Dispose();
                pictureBox1.Image = bmp;
            }
            ));
        }

        private void ffmpegPlayCamera()
        {
            _running = true;
            _decodeThread = new Thread(DecodeRtsp);
            _decodeThread.IsBackground = true;
            _decodeThread.Start();
        }
    }
}
