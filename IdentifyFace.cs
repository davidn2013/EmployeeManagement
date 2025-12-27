using Neurotec.Biometrics;
using Neurotec.Biometrics.Client;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Neurotec.Images;
using System.Drawing;
using System.Windows.Forms;
using Neurotec.Licensing;
using System.Drawing.Drawing2D;

namespace EmployeeManagement
{
    public class IdentifyFace
    {
        private NBiometricClient _biometricClient;
        private NSubject _subject;
        private List<NSubject> _subjects;

        private int _defaultFar;
        private bool _enrollmentDone = false;
        private NBiometricStatus _enrollmentStatus;
        private EmployeeManagement _parent;
        private bool? _isSegmentationActivated;

        public NBiometricClient BiometricClient
        {
            get { return _biometricClient; }
            set
            {
                _biometricClient = value;
                _defaultFar = _biometricClient.MatchingThreshold;
            }
        }

        public EmployeeManagement EmpManagement
        {
            get { return _parent; }
            set
            {
                _parent = value;
            }
        }

        public async void Enroll()
        {
            if (_subjects != null && _subjects.Count > 0)
            {
                try
                {
                    // Create enrollment task
                    var enrollemntTask = new NBiometricTask(NBiometricOperations.Enroll);
                    // Create subjects from templates and set them for enrollment
                    foreach (NSubject t in _subjects)
                    {
                        enrollemntTask.Subjects.Add(t);
                    }
                    // Enrolll subjects
                    var taskAsync = await _biometricClient.PerformTaskAsync(enrollemntTask);
                    //await OnEnrollCompleteAsync(taskAsync);
                    OnEnrollDone(taskAsync.Status);
                }
                catch (Exception ex)
                {
                    Utils.ShowException(ex);
                }
            }
        }

        //private async System.Threading.Tasks.Task OnEnrollCompleteAsync(NBiometricTask r)
        //{
        //    try
        //    {
        //        System.Windows.Forms.MessageBox.Show(string.Format("Enrollment status: {0}", r.Status));                
        //    }
        //    catch (Exception ex)
        //    {
        //        Utils.ShowException(ex);
        //    }
        //}

        private void OnEnrollDone(NBiometricStatus r)
        {
            System.Windows.Forms.MessageBox.Show(string.Format("Enrollment status: {0}", r));
            _enrollmentStatus = r;
        }

        public void OpenTemplates(string folderPath)
        {
            try
            {
                string[] fileNames = Directory.GetFiles(folderPath)
                                  .Select(Path.GetFileName)
                                  .ToArray();
                int templatesCount = fileNames.Length;
                _subjects = new List<NSubject>();
                for (int i = 0; i < templatesCount; i++)
                {
                    NSubject nSubject = NSubject.FromFile(folderPath + fileNames[i]);
                    nSubject.Id = Path.GetFileName(fileNames[i]);
                    _subjects.Add(nSubject);
                }
            }
            catch (Exception ex)
            {
                Utils.ShowException(ex);
            }
        }

        private Bitmap ResizeBitmap(Bitmap source, int width, int height)
        {
            Bitmap result = new Bitmap(width, height);

            using (Graphics g = Graphics.FromImage(result))
            {
                g.CompositingQuality = CompositingQuality.HighQuality;
                g.InterpolationMode = InterpolationMode.HighQualityBicubic;
                g.SmoothingMode = SmoothingMode.HighQuality;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;

                g.DrawImage(source, 0, 0, width, height);
            }

            return result;
        }

        private Bitmap ResizeKeepAspect(Bitmap source, int maxWidth, int maxHeight)
        {
            float ratioX = (float)maxWidth / source.Width;
            float ratioY = (float)maxHeight / source.Height;
            float ratio = Math.Min(ratioX, ratioY);

            int newWidth = (int)(source.Width * ratio);
            int newHeight = (int)(source.Height * ratio);

            return ResizeBitmap(source, newWidth, newHeight);
        }

        public async System.Threading.Tasks.Task IdentifyImage(Bitmap bitmap)
        {
            NBiometricStatus status = NBiometricStatus.InternalError;
            try
            {
                // Clean earlier data before proceeding, enroll new data
                //var clearStatus = await _biometricClient.ClearAsync();

                Bitmap resized = ResizeKeepAspect(bitmap, 640, 480);

                // Create face object
                NImage image = NImage.FromBitmap(resized);
                var face = new NFace { Image = image };
                _subject = new NSubject();
                _subject.Faces.Add(face);

                // Extract a template from the subject
                status = await _biometricClient.CreateTemplateAsync(_subject);
                if (status != NBiometricStatus.Ok)
                {
                    //MessageBox.Show(string.Format("Template was not extracted: {0}.", status), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
                    System.Windows.Forms.MessageBox.Show(string.Format("Template was not extracted: {0}.", status));
                }
            }
            catch (Exception ex)
            {
                Utils.ShowException(ex);
            }
            finally
            {
                await OnCreateTemplateCompleteAsync(status);
            }

            //NBiometricStatus status = NBiometricStatus.InternalError;
            //try
            //{
            //    string fileName = "D:\\Downloads\\a05772dcbfa430fa69b5.jpg";

            //    // Clean earlier data before proceeding, enroll new data
            //    var clearStatus = await _biometricClient.ClearAsync();

            //    // Create face object
            //    var face = new NFace { FileName = fileName };
            //    _subject = new NSubject();
            //    _subject.Faces.Add(face);
            //    // Extract a template from the subject

            //    status = await _biometricClient.CreateTemplateAsync(_subject);
            //    if (status != NBiometricStatus.Ok)
            //    {
            //        //MessageBox.Show(string.Format("Template was not extracted: {0}.", status), Text, MessageBoxButtons.OK, MessageBoxIcon.Error);
            //        System.Windows.Forms.MessageBox.Show(string.Format("Template was not extracted: {0}.", status));
            //    }
            //}
            //catch (Exception ex)
            //{
            //    Utils.ShowException(ex);
            //}
            //finally
            //{
            //    await OnCreateTemplateCompleteAsync(status);
            //}
        }

        private async System.Threading.Tasks.Task OnCreateTemplateCompleteAsync(NBiometricStatus status)
        {
            try
            {
                if (status == NBiometricStatus.Ok)
                {
                    // Identify current subject with enrolled ones
                    var identifyTask = await _biometricClient.IdentifyAsync(_subject);
                    OnIndentifyDone(identifyTask);
                }
            }
            catch (Exception ex)
            {
                Utils.ShowException(ex);
            }
        }

        private void OnIndentifyDone(NBiometricStatus r)
        {
            if (r == NBiometricStatus.Ok || r == NBiometricStatus.MatchNotFound)
            {
                _parent.OnIndentifyDone(_subject, _subjects);
            }
            else
            {
                MessageBox.Show(string.Format("Identification failed: {0}", r));
            }
        }

        public async System.Threading.Tasks.Task ExtractTemplateAsync(string id, Bitmap bitmap)
        {
            //if (_subject == null) return;
            SetBiometricClientParams();

            // Resize bitmap
            Bitmap resized = ResizeKeepAspect(bitmap, 640, 480);

            // Create face object
            NImage image = NImage.FromBitmap(resized);
            var face = new NFace { Image = image };
            _subject = new NSubject();
            _subject.Id = id;
            _subject.Faces.Add(face);

            // Extract template
            var status = await _biometricClient.CreateTemplateAsync(_subject);
            await OnExtractAsyncDone(status);
        }

        private async System.Threading.Tasks.Task OnExtractAsyncDone(NBiometricStatus status)
        {
            try
            {
                if (status == NBiometricStatus.Ok)
                {
                    // Enroll element
                    await EnrollAsync();
                }
            }
            catch (Exception ex)
            {
                Utils.ShowException(ex);
            }
        }

        private async System.Threading.Tasks.Task EnrollAsync()
        {
            if (_subject != null)
            {
                // Create enrollment task
                var enrollemntTask = new NBiometricTask(NBiometricOperations.Enroll);
                // Create subjects from templates and set them for enrollment
                enrollemntTask.Subjects.Add(_subject);
                // Enrolll subject
                var taskAsync = await _biometricClient.PerformTaskAsync(enrollemntTask);
                OnEnrollAsyncDone(taskAsync.Status);
            }
        }

        private void OnEnrollAsyncDone(NBiometricStatus r)
        {
            if (r == NBiometricStatus.Ok)
            {
                _subjects.Add(_subject);
                // Store Enroll Tempplate

                try
                {
                    string templateFile = @"./../../Templates/" + _subject.Id;
                    File.WriteAllBytes(templateFile, _subject.GetTemplateBuffer().ToArray());
                }
                catch (Exception ex)
                {
                    Utils.ShowException(ex);
                }
            }

            System.Windows.Forms.MessageBox.Show(string.Format("Enrollment status: {0}", r));
        }

        private void SetBiometricClientParams()
        {
            if (!_isSegmentationActivated.HasValue)
                _isSegmentationActivated = NLicense.IsComponentActivated("Biometrics.FaceSegmentsDetection");

            _biometricClient.FacesDetectAllFeaturePoints = _isSegmentationActivated.Value;
            _biometricClient.FacesDetermineGender = _isSegmentationActivated.Value;
            _biometricClient.FacesDetermineAge = _isSegmentationActivated.Value;
            _biometricClient.FacesDetectProperties = _isSegmentationActivated.Value;
        }
    }
}
