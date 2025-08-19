using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using MvCamCtrl.NET;
using MvCamCtrl.NET.CameraParams;
using System.Runtime.InteropServices;
using System.Threading;

using System.Drawing.Imaging;
using System.IO.Ports;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading.Tasks;

namespace Dynamic_Camera_Monitor
{
    public partial class Form1 : Form
    {
        // UI Fields
        #region UI Fields


        public static Color ForeGround = ColorTranslator.FromHtml("#FFFFFF");
        public static Color ForeGround200 = ColorTranslator.FromHtml("#999999");
        public static Color BorderBlack = ColorTranslator.FromHtml("#1F1F1F");
        public static Color BorderWhite = ColorTranslator.FromHtml("#E0E0E0");
        public static Color BtnIconEnable = ColorTranslator.FromHtml("#D6D6D6");
        public static Color BtnIconDisalbe = ColorTranslator.FromHtml("#5C5C5C");
        public static Color CamSizeBG = ColorTranslator.FromHtml("#28292D");
        public static Color MainBg = ColorTranslator.FromHtml("#1E1E1E");
        public static Color Dark1 = ColorTranslator.FromHtml("#1F1F1F");
        public static Color orange700 = ColorTranslator.FromHtml("#f1592a");
        public static Color orange = ColorTranslator.FromHtml("#F76900");
        public static Color GrayBG = ColorTranslator.FromHtml("#2E2E2E");



        public static Color GraySeconde = ColorTranslator.FromHtml("#3D3D3D");
        public static Color ForeGroundBlack = ColorTranslator.FromHtml("#000000");
        public static Color BtnDefaultBg = ColorTranslator.FromHtml("#222222");
        public static Color BtnPrimaryBg = ColorTranslator.FromHtml("#403E3A");
        public static Color CardBg = ColorTranslator.FromHtml("#464646");
        public static Color NavbarBg = ColorTranslator.FromHtml("#292727");
        public static Color BtnActiveBg = ColorTranslator.FromHtml("#ebe9fc");
        public static Color DarkBg = ColorTranslator.FromHtml("#222222");
        public static Color DashColor = ColorTranslator.FromHtml("#616161");
        public static Color BorderBtnBrown = ColorTranslator.FromHtml("#343434");
        public static Color BorderBtnWhite = ColorTranslator.FromHtml("#616161");
        public static Color EmergencyRed = ColorTranslator.FromHtml("#f92f60");
        public static Color ActiveColor = ColorTranslator.FromHtml("#00d26a");

        public static Color BtnColorBG = ColorTranslator.FromHtml("#000");


        public static int MarginYScreenXl = 24;
        public static int MarginYScreenLg = 12;
        public static int MainBorderRadius = 24;

        public static FontFamily CenturyGothic = new FontFamily("Century Gothic");
        Font FontSM = new Font(CenturyGothic, 8);
        Font FontMD = new Font(CenturyGothic, 10);
        Font FontLG = new Font(CenturyGothic, 12, FontStyle.Bold);
        Font FontXL = new Font(CenturyGothic, 14, FontStyle.Bold);


        #endregion

        #region My Cam
        private CCamera m_MyCamera = new CCamera();
        List<CCameraInfo> m_ltDeviceList = new List<CCameraInfo>();


        bool m_bGrabbing = false;
        Thread m_hReceiveThread = null;

        // ch:用于从驱动获取图像的缓存 | en:Buffer for getting image from driver
        private static Object BufForDriverLock = new Object();
        CImage m_pcImgForDriver;          // 图像信息
        CFrameSpecInfo m_pcImgSpecInfo;   // 图像的水印信息

        // ch:Bitmap | en:Bitmap
        Bitmap m_pcBitmap = null;
        PixelFormat m_enBitmapPixelFormat = PixelFormat.DontCare;
        MV_CAM_TRIGGER_MODE m_enTriggerMode = MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_OFF;
        MV_CAM_TRIGGER_SOURCE m_enTriggerSource = MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE0;


        private bool m_bRotateImage = false;
        private MV_IMG_ROTATION_ANGLE m_rotationAngle = MV_IMG_ROTATION_ANGLE.MV_IMAGE_ROTATE_90;

        // Method to enable/disable rotation
        public void SetRotation(bool enable, MV_IMG_ROTATION_ANGLE angle = MV_IMG_ROTATION_ANGLE.MV_IMAGE_ROTATE_90)
        {
            m_bRotateImage = enable;
            m_rotationAngle = angle;
        }

        CEnumValue m_pcTriggerSelector = new CEnumValue();  // 触发选项
        CEnumValue m_pcTriggerMode = new CEnumValue();      // 触发模式
        CEnumValue m_pcTriggerSource = new CEnumValue();    // 触发源
        CEnumValue m_pcPixelFormat = new CEnumValue();      // 像素格式
        CEnumValue m_pcImgCompressMode = new CEnumValue();  // HB模式
        CEnumValue m_pcPreampGain = new CEnumValue();       // 模拟增益


        #endregion

        private bool isCamConn = false;
        private bool isShowPoint = false;
        public Form1()
        {
            InitializeComponent();
            TreeView tree = TvUSB.InnerTreeView;
            var rootGigE = new TreeNode("GigE");
            rootGigE.Nodes.Add(new TreeNode("Ethernet[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Bluetooth Network Connection[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Wifi[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Local Area Connection * 1[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Local Area Connection * 2[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Ethernet[0.0.0.0]"));

            var rootUSB = new TreeNode("USB");
            var controller = new TreeNode("USB xHCI Compliant Host Controller");
            var device = new TreeNode("MV-CU013-A0UM (DA5279942)");

            controller.Nodes.Add(device);
            rootUSB.Nodes.Add(controller);
            tree.Nodes.Add(rootGigE);
            tree.Nodes.Add(rootUSB);
            TvUSB.NodeMouseClick += TvUSB_NodeMouseClick;

            this.AutoScaleMode = AutoScaleMode.None;
            this.Size = new Size(1200, 680);
            this.SetStyle(ControlStyles.ResizeRedraw, true);
            this.DoubleBuffered = true;
            this.BackColor = Color.FromArgb(30, 30, 30);
            PnlNavLine.Height = 2;
            PnlNav.Height = 80;

            #region NavLeft
            lbDvcName2.ForeColor = ForeGround200;

            #endregion
            splitContainerInner.SplitterWidth = 1;
            splitContainerMain.SplitterWidth = 2;

            tbFeature.TabPages[0].ToolTipText = "Control";
            tbFeature.TabPages[1].ToolTipText = "Common Feature";
            tbFeature.TabPages[2].ToolTipText = "Trigger";
            tbFeature.TabPages[3].ToolTipText = "Advance Settings";

            splitContainerMain.SplitterDistance = 900;
            PnlControlMap.Height = PnlXYMap.Width;

            GuidUI();

            DeviceListAcq();
            Control.CheckForIllegalCrossThreadCalls = false;

        }

        private void TvUSB_NodeMouseClick(object sender, TreeNodeMouseClickEventArgs e)
        {
            if (e.Node.Tag is int index && index >= 0 && index < m_ltDeviceList.Count)
            {
                //CCameraInfo selectedDevice = m_ltDeviceList[index];
                OpenDevice(index);
            }
        }


        private void OpenDevice(int deviceIdx)
        {
            if (0 == m_ltDeviceList.Count || -1 == deviceIdx)
            {
                ShowErrorMsg("No device, please enumerate device", 0);
                return;
            }
            // Get selected device information
            CCameraInfo device = m_ltDeviceList[deviceIdx];

            // Open device
            if (null == m_MyCamera)
            {
                m_MyCamera = new CCamera();
                if (null == m_MyCamera)
                {
                    return;
                }
            }

            int nRet = m_MyCamera.CreateHandle(ref device);
            if (CErrorDefine.MV_OK != nRet)
            {
                ShowErrorMsg("Create device Handle fail!", nRet);
                return;
            }

            nRet = m_MyCamera.OpenDevice();
            if (CErrorDefine.MV_OK != nRet)
            {
                m_MyCamera.DestroyHandle();
                ShowErrorMsg("Device open fail!", nRet);
                return;
            }

            // Detection network optimal package size(It only works for the GigE camera)
            if (device.nTLayerType == CSystem.MV_GIGE_DEVICE)
            {
                int nPacketSize = m_MyCamera.GIGE_GetOptimalPacketSize();
                if (0 < nPacketSize)
                {
                    nRet = m_MyCamera.SetIntValue("GevSCPSPacketSize", (uint)nPacketSize);
                    if (nRet != CErrorDefine.MV_OK)
                    {
                        ShowErrorMsg("Set Packet Size failed!", nRet);
                    }
                }
            }

            // Set Continues Aquisition Mode
            m_MyCamera.SetEnumValue("AcquisitionMode", (uint)MV_CAM_ACQUISITION_MODE.MV_ACQ_MODE_CONTINUOUS);

            //// Get parameters
            //Get_ImageCompressionMode();
            //Get_PreampGain();
            //Get_TriggerMode();
            //Get_TriggerSelector();
            //Get_TriggerSource();
            //Get_PixelFormat();
            //bnGetParam_Click(null, null);

            // Control operation
            BtnConn.Image = Properties.Resources.icon_connect_orange;
            isCamConn = true;
            GuidUIAcq(true);

        }
        private void GuidUIAcq(bool Enable)
        {
            BtnAcq.Enabled = Enable;
            btnStartGrab.Enabled = Enable;
            BtnAcq.Image = Properties.Resources.icon_start_mid_gray;
            btnStartGrab.Image = Properties.Resources.icon_play;


            if (Enable)
                return;
            BtnAcq.Image = Properties.Resources.icon_play_gray;
            btnStartGrab.Image = Properties.Resources.icon_play_gray;

        }

        #region Cam Logic
        private void ShowErrorMsg(string csMessage, int nErrorNum)
        {
            string errorMsg;
            if (nErrorNum == 0)
            {
                errorMsg = csMessage;
            }
            else
            {
                errorMsg = csMessage + ": Error =" + String.Format("{0:X}", nErrorNum);
            }

            switch (nErrorNum)
            {
                case CErrorDefine.MV_E_HANDLE: errorMsg += " Error or invalid handle "; break;
                case CErrorDefine.MV_E_SUPPORT: errorMsg += " Not supported function "; break;
                case CErrorDefine.MV_E_BUFOVER: errorMsg += " Cache is full "; break;
                case CErrorDefine.MV_E_CALLORDER: errorMsg += " Function calling order error "; break;
                case CErrorDefine.MV_E_PARAMETER: errorMsg += " Incorrect parameter "; break;
                case CErrorDefine.MV_E_RESOURCE: errorMsg += " Applying resource failed "; break;
                case CErrorDefine.MV_E_NODATA: errorMsg += " No data "; break;
                case CErrorDefine.MV_E_PRECONDITION: errorMsg += " Precondition error, or running environment changed "; break;
                case CErrorDefine.MV_E_VERSION: errorMsg += " Version mismatches "; break;
                case CErrorDefine.MV_E_NOENOUGH_BUF: errorMsg += " Insufficient memory "; break;
                case CErrorDefine.MV_E_UNKNOW: errorMsg += " Unknown error "; break;
                case CErrorDefine.MV_E_GC_GENERIC: errorMsg += " General error "; break;
                case CErrorDefine.MV_E_GC_ACCESS: errorMsg += " Node accessing condition error "; break;
                case CErrorDefine.MV_E_ACCESS_DENIED: errorMsg += " No permission "; break;
                case CErrorDefine.MV_E_BUSY: errorMsg += " Device is busy, or network disconnected "; break;
                case CErrorDefine.MV_E_NETER: errorMsg += " Network error "; break;
            }

            MessageBox.Show(errorMsg, "PROMPT");
        }

        private Boolean IsMonoData(MvGvspPixelType enPixelType)
        {
            switch (enPixelType)
            {
                case MvGvspPixelType.PixelType_Gvsp_Mono8:
                case MvGvspPixelType.PixelType_Gvsp_Mono8_Signed:
                case MvGvspPixelType.PixelType_Gvsp_Mono10:
                case MvGvspPixelType.PixelType_Gvsp_Mono10_Packed:
                case MvGvspPixelType.PixelType_Gvsp_Mono12:
                case MvGvspPixelType.PixelType_Gvsp_Mono12_Packed:
                case MvGvspPixelType.PixelType_Gvsp_Mono14:
                case MvGvspPixelType.PixelType_Gvsp_Mono16:
                case MvGvspPixelType.PixelType_Gvsp_HB_Mono8:
                case MvGvspPixelType.PixelType_Gvsp_HB_Mono10:
                case MvGvspPixelType.PixelType_Gvsp_HB_Mono10_Packed:
                case MvGvspPixelType.PixelType_Gvsp_HB_Mono12:
                case MvGvspPixelType.PixelType_Gvsp_HB_Mono12_Packed:
                case MvGvspPixelType.PixelType_Gvsp_HB_Mono16:
                    return true;
                default:
                    return false;
            }
        }

        private void DeviceListAcq()
        {
            GC.Collect();
            m_ltDeviceList.Clear();

            int nRet = CSystem.EnumDevices(CSystem.MV_GIGE_DEVICE | CSystem.MV_USB_DEVICE, ref m_ltDeviceList);
            if (nRet != 0)
            {
                ShowErrorMsg("Enumerate devices fail!", nRet);
                return;
            }

            // Prepare tree
            TreeView tree = TvUSB.InnerTreeView;
            tree.Nodes.Clear();
            var rootGigE = new TreeNode("GigE");
            rootGigE.Nodes.Add(new TreeNode("Ethernet[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Bluetooth Network Connection[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Wifi[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Local Area Connection * 1[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Local Area Connection * 2[0.0.0.0]"));
            rootGigE.Nodes.Add(new TreeNode("Ethernet[0.0.0.0]"));

            var rootUSB = new TreeNode("USB");

            for (int i = 0; i < m_ltDeviceList.Count; i++)
            {
                var device = m_ltDeviceList[i];
                string displayName = "";
                TreeNode deviceNode = null;

                if (device.nTLayerType == CSystem.MV_USB_DEVICE)
                {
                    var usbInfo = (CUSBCameraInfo)device;

                    displayName = !string.IsNullOrEmpty(usbInfo.UserDefinedName)
                        ? $"U3V: {usbInfo.UserDefinedName} ({usbInfo.chSerialNumber})"
                        : $"U3V: {usbInfo.chManufacturerName} {usbInfo.chModelName} ({usbInfo.chSerialNumber})";

                    deviceNode = new TreeNode(displayName);
                    deviceNode.Tag = i;

                    rootUSB.Nodes.Add(deviceNode);
                }
                else if (device.nTLayerType == CSystem.MV_GIGE_DEVICE)
                {
                    var gigeInfo = (CGigECameraInfo)device;

                    displayName = !string.IsNullOrEmpty(gigeInfo.UserDefinedName)
                        ? $"GEV: {gigeInfo.UserDefinedName} ({gigeInfo.chSerialNumber})"
                        : $"GEV: {gigeInfo.chManufacturerName} {gigeInfo.chModelName} ({gigeInfo.chSerialNumber})";

                    deviceNode = new TreeNode(displayName);
                    deviceNode.Tag = i;

                    rootGigE.Nodes.Add(deviceNode);
                }
            }

            // Add only non-empty root categories
            if (rootUSB.Nodes.Count > 0) tree.Nodes.Add(rootUSB);
            if (rootGigE.Nodes.Count > 0) tree.Nodes.Add(rootGigE);

            tree.ExpandAll();

            if (m_ltDeviceList.Count == 0)
                ShowErrorMsg("No devices found", 0);
        }


        #endregion

        protected override void WndProc(ref Message m)
        {
            const int RESIZE_HANDLE_SIZE = 10;
            const int WM_NCHITTEST = 0x84;
            const int HTCLIENT = 1;
            const int HTLEFT = 10;
            const int HTRIGHT = 11;
            const int HTTOP = 12;
            const int HTTOPLEFT = 13;
            const int HTTOPRIGHT = 14;
            const int HTBOTTOM = 15;
            const int HTBOTTOMLEFT = 16;
            const int HTBOTTOMRIGHT = 17;

            if (m.Msg == WM_NCHITTEST)
            {
                base.WndProc(ref m);
                Point screenPoint = new Point(m.LParam.ToInt32());
                Point clientPoint = this.PointToClient(screenPoint);

                if (clientPoint.Y <= RESIZE_HANDLE_SIZE)
                {
                    if (clientPoint.X <= RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTTOPLEFT;
                    else if (clientPoint.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTTOPRIGHT;
                    else
                        m.Result = (IntPtr)HTTOP;
                }
                else if (clientPoint.Y >= this.ClientSize.Height - RESIZE_HANDLE_SIZE)
                {
                    if (clientPoint.X <= RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTBOTTOMLEFT;
                    else if (clientPoint.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE)
                        m.Result = (IntPtr)HTBOTTOMRIGHT;
                    else
                        m.Result = (IntPtr)HTBOTTOM;
                }
                else if (clientPoint.X <= RESIZE_HANDLE_SIZE)
                {
                    m.Result = (IntPtr)HTLEFT;
                }
                else if (clientPoint.X >= this.ClientSize.Width - RESIZE_HANDLE_SIZE)
                {
                    m.Result = (IntPtr)HTRIGHT;
                }
                else
                {
                    m.Result = (IntPtr)HTCLIENT;
                }

                return;
            }

            base.WndProc(ref m);
        }

        private Image ResizeImage(Image image, int width, int height)
        {
            Bitmap resized = new Bitmap(width, height);
            using (Graphics g = Graphics.FromImage(resized))
            {
                g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
                g.DrawImage(image, 0, 0, width, height);
            }
            return resized;
        }

        private Bitmap MergeImagesZigzag(List<Image> images, int imagesPerRow)
        {
            if (images.Count == 0 || imagesPerRow <= 0)
                throw new ArgumentException("Invalid input");

            int rows = (int)Math.Ceiling(images.Count / (float)imagesPerRow);
            int maxImageWidth = images.Max(img => img.Width);
            int maxImageHeight = images.Max(img => img.Height);

            int finalWidth = imagesPerRow * maxImageWidth;
            int finalHeight = rows * maxImageHeight;

            Bitmap bitmap = new Bitmap(finalWidth, finalHeight);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);

                for (int index = 0; index < images.Count; index++)
                {
                    int row = index / imagesPerRow;
                    int colInRow = index % imagesPerRow;

                    int x, y = row * maxImageHeight;

                    // Zigzag: even row -> left to right; odd row -> right to left
                    if (row % 2 == 0)
                        x = colInRow * maxImageWidth;
                    else
                        x = (imagesPerRow - 1 - colInRow) * maxImageWidth;

                    g.DrawImage(images[index], x, y);
                }
            }

            return bitmap;
        }

        private Bitmap MergeImagesLine(List<Image> images, int imagesPerRow)
        {
            if (images.Count == 0 || imagesPerRow <= 0)
                throw new ArgumentException("Invalid input");

            int maxImageWidth = images.Max(img => img.Width);
            int maxImageHeight = images.Max(img => img.Height);

            // 50% overlap offsets
            int xOffset = 1 * maxImageWidth;
            int yOffset = 1*maxImageHeight ;

            int rows = (int)Math.Ceiling(images.Count / (float)imagesPerRow);
            int finalWidth = xOffset * (imagesPerRow - 1) + maxImageWidth;
            int finalHeight = yOffset * (rows - 1) + maxImageHeight;

            Bitmap bitmap = new Bitmap(finalWidth, finalHeight);
            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);

                for (int index = 0; index < images.Count; index++)
                {
                    int row = index / imagesPerRow;
                    int col = index % imagesPerRow;

                    int x = col * xOffset;
                    int y = row * yOffset;

                    g.DrawImage(images[index], x, y, maxImageWidth, maxImageHeight);
                }
            }

            return bitmap;
        }


        private Bitmap MergeImages(IEnumerable<Image> images)
        {
            var totalWidth = images.Sum(i => i.Width);
            var maxHeight = images.Max(i => i.Height);

            Bitmap bitmap = new Bitmap(totalWidth, maxHeight);
            var currentXPos = 0;

            using (Graphics g = Graphics.FromImage(bitmap))
            {
                g.Clear(Color.Transparent);
                foreach (var image in images)
                {
                    g.DrawImage(image, currentXPos, 0);
                    currentXPos += image.Width;
                }
            }

            return bitmap;
        }

        private List<Image> LoadImagesFromFolder(string folderPath)
        {
            var imageList = new List<Image>();

            var files = Directory.GetFiles(folderPath, "*.*")
                .Where(f => f.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".png", StringComparison.OrdinalIgnoreCase)
                         || f.EndsWith(".bmp", StringComparison.OrdinalIgnoreCase))
                .Select(f => new FileInfo(f))
                .OrderBy(f => f.CreationTime) // ✅ Sort by creation time
                .ToList();

            foreach (var fileInfo in files)
            {
                try
                {
                    imageList.Add(Image.FromFile(fileInfo.FullName));
                }
                catch
                {
                    MessageBox.Show($"Failed to load image: {fileInfo.FullName}");
                }
            }

            return imageList;
        }

        private void BtnMerge_Click(object sender, EventArgs e)
        {
            using (var fbd = new FolderBrowserDialog())
            {
                if (fbd.ShowDialog() == DialogResult.OK)
                {
                    int targetWidth = 300;  // or any size you choose
                    int targetHeight = 300;
                    List<Image> myImageList = LoadImagesFromFolder(fbd.SelectedPath);
                    if (myImageList.Count == 0)
                    {
                        MessageBox.Show("No images found in the selected folder.");
                        return;
                    }

                    List<Image> normalizedList = myImageList
                        .Select(img => ResizeImage(img, targetWidth, targetHeight))
                        .ToList();

                    Bitmap merged = MergeImagesLine(normalizedList, 3);

                    if (pictureBox1.Image != null)
                        pictureBox1.Image.Dispose();

                    pictureBox1.Image = merged;

                    // Dispose source images
                    foreach (var img in myImageList)
                        img.Dispose();
                }
            }
        }

        private void BtnSave_Click(object sender, EventArgs e)
        {
            using (SaveFileDialog sfd = new SaveFileDialog())
            {
                sfd.Filter = "PNG Files|*.png";
                sfd.FileName = "merged.png";
                if (sfd.ShowDialog() == DialogResult.OK)
                {
                    pictureBox1.Image.Save(sfd.FileName, System.Drawing.Imaging.ImageFormat.Png);
                }
            }
        }
                float realityX; // ratio image and reality
        float realityY;
        private void textBox4_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                realityX = float.Parse(textBox4.Text);
            }
        }

        private void textBox3_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                realityY = float.Parse(textBox3.Text);
            }
        }

        private void calMergeImg()
        {
            float Nox = float.Parse(tBx.Text);
            float Noy = float.Parse(tBy.Text);
            if (!sp_main.IsOpen)
                return;
            string Pos = "";
            for (int i = 0; i < Noy; i++)
            {
                Pos = "WR " + "CM" + "8480" + ".L" + " " + (95 - realityX * (i + 1)) * 2500 + "\r";
                sp_main.Write(Pos);
                for (int j = 0; j < Nox; j++)
                {
                    // X Axis
                    Pos = "WR " + "CM" + "8080" + ".L" + " " + (realityX * (j + 1) - 95) * 2500 + "\r";
                    sp_main.Write(Pos);
                    string StartRunX = "WR " + "MR" + "505" + " " + "1" + "\r";
                    sp_main.Write(StartRunX);
                    Thread.Sleep(10);

                    string response = "";
                    while (true)
                    {
                        sp_main.DiscardInBuffer();
                        sp_main.Write("RD MR605\r");
                        response = sp_main.ReadLine().Trim();
                        if (response == "1")
                        {
                            if (false == m_bGrabbing)
                            {
                                ShowErrorMsg("Not Start Grabbing", 0);
                                return;
                            }

                            CSaveImgToFileParam stSaveFileParam = new CSaveImgToFileParam();

                            lock (BufForDriverLock)
                            {
                                if (m_pcImgForDriver.FrameLen == 0)
                                {
                                    ShowErrorMsg("Save Bmp Fail!", 0);
                                    return;
                                }
                                stSaveFileParam.ImageType = MV_SAVE_IAMGE_TYPE.MV_IMAGE_BMP;
                                stSaveFileParam.Image = m_pcImgForDriver;
                                stSaveFileParam.MethodValue = 2;
                                stSaveFileParam.ImagePath = "Image_w" + stSaveFileParam.Image.Width.ToString() + "_h" + stSaveFileParam.Image.Height.ToString() + "_fn" + m_pcImgSpecInfo.FrameNum.ToString() + ".bmp";
                                int nRet = m_MyCamera.SaveImageToFile(ref stSaveFileParam);
                                if (CErrorDefine.MV_OK != nRet)
                                {
                                    ShowErrorMsg("Save Bmp Fail!", nRet);
                                    return;
                                }
                            }

                            break;
                        }

                    }


                }

            }
        }

        private async void button2_Click(object sender, EventArgs e)
        {
            button2.Enabled = false;
            await Task.Run(() => calMergeImg());
            button2.Enabled = true;
            MessageBox.Show("Merge img success");
        }

        #region button nav handle
        private bool isMaxScreen;
        private Size prevSize;
        private bool isMainDragging;
        private Point startPoint;
        private void BtnClose_Click(object sender, EventArgs e)
        {
            // Reset flow flag bit

            this.Close();

        }

        private void BtnHidden_Click(object sender, EventArgs e)
        {
            WindowState = FormWindowState.Minimized;
        }
        private void BtnMaxScreen_Click(object sender, EventArgs e)
        {
            if (isMaxScreen)
            {
                this.WindowState = FormWindowState.Normal;
                this.Size = prevSize; // ← restore the previous size
                BtnResize.Image = Properties.Resources.icon_square;
            }
            else
            {
                if (this.WindowState == FormWindowState.Normal)
                {
                    prevSize = this.Size; // store current size before maximizing
                }

                this.WindowState = FormWindowState.Maximized;
                BtnResize.Image = Properties.Resources.icon_restore_down;
            }

            isMaxScreen = !isMaxScreen;
        }
        #endregion


        private void Test()
        {
            StringBuilder strNameBuf = new StringBuilder(256);
            uint nIndex = 0;

            while (true)
            {
                int result = m_MyCamera.OpenParamsGUI();
                if (result != 0)
                    break; // No more features or error

                nIndex++;
            }
        }


        private void PnlNav_MouseDown(object sender, MouseEventArgs e)
        {
            isMainDragging = true;
            startPoint = new Point(e.X, e.Y);
        }

        private void PnlNav_MouseMove(object sender, MouseEventArgs e)
        {
            if (isMainDragging)
            {
                Point newPoint = PointToScreen(new Point(e.X, e.Y));
                this.Location = new Point(newPoint.X - startPoint.X, newPoint.Y - startPoint.Y);
            }
        }

        private void PnlNav_MouseUp(object sender, MouseEventArgs e)
        {
            isMainDragging = false;
        }

        private void Form1_Paint(object sender, PaintEventArgs e)
        {
            Color borderColor = Color.FromArgb(153, 153, 153);
            int thickness = 1;

            using (Pen pen = new Pen(borderColor, thickness))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                // Draw left
                e.Graphics.DrawLine(pen, 0, 0, 0, this.Height);
                // Draw bottom
                e.Graphics.DrawLine(pen, 0, this.Height - 1, this.Width, this.Height - 1);
                // Draw right
                e.Graphics.DrawLine(pen, this.Width - 1, 0, this.Width - 1, this.Height);
            }
        }
        private void Form1_Load(object sender, EventArgs e)
        {
            LbDL.Location = new Point(8, (PnlNavLeft.Height - LbDL.Height) / 2);
            lbDvcName1.Location = new Point(8, (PnlDvcName1.Height - lbDvcName1.Height) / 2);
            lbDvcName2.Location = new Point(8, (PnlDvcName2.Height - lbDvcName2.Height) / 2);
            GuidBtnUI();
        }

        private bool isNavLeftShow = true;
        private void PbNavLeftBtn_MouseEnter(object sender, EventArgs e)
        {
            if (isNavLeftShow)
                PbNavLeftBtn.Image = Properties.Resources.double_arrow_left_orange;
            else
                PbNavLeftBtn.Image = Properties.Resources.double_arrow_right_orange;

        }

        private void PbNavLeftBtn_MouseLeave(object sender, EventArgs e)
        {
            if (isNavLeftShow)
                PbNavLeftBtn.Image = Properties.Resources.double_arrow_left;
            else
                PbNavLeftBtn.Image = Properties.Resources.double_arrow_right;
        }

        private void PbNavLeftBtn_Click(object sender, EventArgs e)
        {
            if (isNavLeftShow)
            {
                PbNavLeftBtn.Width = 36;
                splitContainerInner.Panel1MinSize = 36;
                splitContainerInner.SplitterDistance = 36;
                TvUSB.Visible = false;
            }
            else
            {
                PbNavLeftBtn.Width = 24;
                splitContainerInner.Panel1MinSize = 232;
                splitContainerInner.SplitterDistance = 232;
                TvUSB.Visible = true;
            }
            isNavLeftShow = !isNavLeftShow;
            GuidUI();
        }

        private void PnlConnBtn_Paint(object sender, PaintEventArgs e)
        {
            using (Pen pen = new Pen(BorderBlack, 1))
            {
                pen.Alignment = System.Drawing.Drawing2D.PenAlignment.Inset;

                e.Graphics.DrawLine(pen, 0, 0, this.Width, 0);
            }
        }
        private void GuidNavUI(bool Enable)
        {
            PnlConnBtn.Visible = Enable;
        }
        private void GuidCamUI(bool Enable)
        {
            //splitContainerMain.Panel2Collapsed = Enable;
        }
        private void GuidUI()
        {
            GuidNavUI(isNavLeftShow);
            GuidCamUI(isCamConn);
        }

        private void GuidBtnUI()
        {
            #region List button control

            BtnOri.Location = new Point(72, 86);

            int BtnOriSize = 48;
            int BtnCnlSizeH = 126;
            int BtnCnlSizeN = 66;

            BtnOri.Size = new Size(BtnOriSize, BtnOriSize);
            BtnUpHight.Size = new Size(BtnCnlSizeH, BtnCnlSizeH);
            BtnRightHight.Size = new Size(BtnCnlSizeH, BtnCnlSizeH);
            BtnDownHight.Size = new Size(BtnCnlSizeH, BtnCnlSizeH);
            BtnLeftHight.Size = new Size(BtnCnlSizeH, BtnCnlSizeH);

            BtnUpNor.Size = new Size(BtnCnlSizeN, BtnCnlSizeN);
            BtnRightNor.Size = new Size(BtnCnlSizeN, BtnCnlSizeN);
            BtnDownNor.Size = new Size(BtnCnlSizeN, BtnCnlSizeN);
            BtnLeftNor.Size = new Size(BtnCnlSizeN, BtnCnlSizeN);

            int BasePosX = BtnOri.Location.X;
            int BasePosY = BtnOri.Location.Y;


            BtnUpHight.Location = new Point(BasePosX + BtnOriSize / 2 - BtnCnlSizeH / 2, BasePosY + BtnOriSize / 2 - BtnCnlSizeH - 2);
            BtnUpNor.Location = new Point(BasePosX + BtnOriSize / 2 - BtnCnlSizeN / 2, BasePosY + BtnOriSize / 2 - BtnCnlSizeN - 2);
            BtnRightHight.Location = new Point(BasePosX + BtnOriSize / 2 + 2, BasePosY + BtnOriSize / 2 - BtnCnlSizeH / 2);
            BtnRightNor.Location = new Point(BasePosX + BtnOriSize / 2 + 2, BasePosY + BtnOriSize / 2 - BtnCnlSizeN / 2);
            BtnDownHight.Location = new Point(BasePosX + BtnOriSize / 2 - BtnCnlSizeH / 2, BasePosY + BtnOriSize / 2 + 2);
            BtnDownNor.Location = new Point(BasePosX + BtnOriSize / 2 - BtnCnlSizeN / 2, BasePosY + BtnOriSize / 2 + 2);
            BtnLeftHight.Location = new Point(BasePosX + BtnOriSize / 2 - BtnCnlSizeH - 2, BasePosY + BtnOriSize / 2 - BtnCnlSizeH / 2);
            BtnLeftNor.Location = new Point(BasePosX + BtnOriSize / 2 - BtnCnlSizeN - 2, BasePosY + BtnOriSize / 2 - BtnCnlSizeN / 2);


            #endregion
            PnlControlMap.Height = PnlXYMap.Width;

        }

        private void splitContainerMain_SplitterMoved(object sender, SplitterEventArgs e)
        {
            GuidBtnUI();
        }

        private void BtnUpNor_Click(object sender, EventArgs e)
        {

        }

        private void BtnLeftNor_Click(object sender, EventArgs e)
        {

        }

        private void BtnDownNor_Click(object sender, EventArgs e)
        {

        }

        private void BtnRightNor_Click(object sender, EventArgs e)
        {

        }

        private void splitContainerMain_SplitterMoving(object sender, SplitterCancelEventArgs e)
        {
            //int maxPanel2Width = 380;
            //int proposedPanel2Width = splitContainerMain.Width - e.SplitX;

            //if (proposedPanel2Width > maxPanel2Width)
            //{
            //    e.Cancel = true; // stop the user from dragging further
            //}
            //PnlControlMap.Height = PnlXYMap.Width;
        }

        private void BtnRsSearch_Click(object sender, EventArgs e)
        {
            DeviceListAcq();
        }

        private void BtnRsSearch_MouseEnter(object sender, EventArgs e)
        {
            BtnRsSearch.Image = Properties.Resources.icon_reset_orange;
        }

        private void BtnRsSearch_MouseLeave(object sender, EventArgs e)
        {
            BtnRsSearch.Image = Properties.Resources.icon_reset_mid_gray;

        }

        private void BtnConn_Click(object sender, EventArgs e)
        {
            if (!isCamConn)
                OpenDevice(0);
            else
            {
                if (m_bGrabbing == true)
                {
                    m_bGrabbing = false;
                    m_hReceiveThread.Join();
                }

                // Close Device
                m_MyCamera.CloseDevice();
                m_MyCamera.DestroyHandle();

                // Control Operation
                SetCtrlWhenClose();
            }

        }

        private void SetCtrlWhenClose()
        {
            BtnConn.Image = Properties.Resources.icon_connect_mid_gray;
            isCamConn = false;
            GuidUIAcq(false);
        }

        private void BtnAcq_Click(object sender, EventArgs e)
        {
            if (m_bGrabbing)
                StopAcq();
            else
                StartAcq();
        }
        private void StartAcq()
        {
            // ch:前置配置 | en:pre-operation
            int nRet = NecessaryOperBeforeGrab();
            if (CErrorDefine.MV_OK != nRet)
            {
                return;
            }

            // ch:标志位置位true | en:Set position bit true
            m_bGrabbing = true;

            m_hReceiveThread = new Thread(ReceiveThreadProcess);
            m_hReceiveThread.Start();

            // ch:开始采集 | en:Start Grabbing
            nRet = m_MyCamera.StartGrabbing();
            if (CErrorDefine.MV_OK != nRet)
            {
                m_bGrabbing = false;
                m_hReceiveThread.Join();
                ShowErrorMsg("Start Grabbing Fail!", nRet);
                return;
            }
            // Control Operation
            SetCtrlWhenStartGrab();
        }

        private void StopAcq()
        {
            m_bGrabbing = false;
            m_hReceiveThread.Join();

            // ch:停止采集 | en:Stop Grabbing
            int nRet = m_MyCamera.StopGrabbing();
            if (nRet != CErrorDefine.MV_OK)
            {
                ShowErrorMsg("Stop Grabbing Fail!", nRet);
            }
            // Control Operation
            SetCtrlWhenStopGrab();
        }

        private void SetCtrlWhenStopGrab()
        {
            BtnAcq.Image = Properties.Resources.icon_start_mid_gray;
            btnStartGrab.Image = Properties.Resources.icon_play;
            BtnSaveBmp.Enabled = false;
            BtnShowPoint.Enabled = false;
            BtnSaveBmp.Image = Properties.Resources.icon_camera_gray;
            BtnShowPoint.Image = Properties.Resources.icon_show_cross_line_gray;
        }

        private void SetCtrlWhenStartGrab()
        {
            //btnStartGrab.Enabled = false;
            //btnStopGrab.Enabled = true;

            if ((MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON == m_enTriggerMode)
                && (MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE == m_enTriggerSource) && m_bGrabbing)
            {
                //btnTriggerExec.Enabled = true;
            }
            BtnAcq.Image = Properties.Resources.icon_stop_mid_gray;
            btnStartGrab.Image = Properties.Resources.icon_stop;
            BtnSaveBmp.Enabled = true;
            BtnShowPoint.Enabled = true;
            BtnSaveBmp.Image = Properties.Resources.icon_camera;
            BtnShowPoint.Image = Properties.Resources.icon_show_cross_line;

            //btnSaveJpg.Enabled = true;
            //btnSaveTiff.Enabled = true;
            //btnSavePng.Enabled = true;
            //cmbPixelFormat.Enabled = false;
            //cmbHBMode.Enabled = false;
        }

        private Int32 NecessaryOperBeforeGrab()
        {
            // :Get Iamge Width
            CIntValue pcWidth = new CIntValue();
            int nRet = m_MyCamera.GetIntValue("WidthMax", ref pcWidth);
            if (CErrorDefine.MV_OK != nRet)
            {
                ShowErrorMsg("Get Width Info Fail!", nRet);
                return nRet;
            }

            // Get Iamge Height
            CIntValue pcHeight = new CIntValue();
            nRet = m_MyCamera.GetIntValue("HeightMax", ref pcHeight);
            if (CErrorDefine.MV_OK != nRet)
            {
                ShowErrorMsg("Get Height Info Fail!", nRet);
                return nRet;
            }
            // ch:取像素格式 | en:Get Pixel Format
            CEnumValue m_pcPixelFormat = new CEnumValue();
            nRet = m_MyCamera.GetEnumValue("PixelFormat", ref m_pcPixelFormat);
            if (CErrorDefine.MV_OK != nRet)
            {
                ShowErrorMsg("Get Pixel Format Fail!", nRet);
                return nRet;
            }

            // ch:设置bitmap像素格式
            if ((Int32)MvGvspPixelType.PixelType_Gvsp_Undefined == (Int32)m_pcPixelFormat.CurValue)
            {
                ShowErrorMsg("Unknown Pixel Format!", CErrorDefine.MV_E_UNKNOW);
                return CErrorDefine.MV_E_UNKNOW;
            }
            else if (IsMonoData((MvGvspPixelType)m_pcPixelFormat.CurValue))
            {
                m_enBitmapPixelFormat = PixelFormat.Format8bppIndexed;
            }
            else
            {
                m_enBitmapPixelFormat = PixelFormat.Format24bppRgb;
            }

            if (null != m_pcBitmap)
            {
                m_pcBitmap.Dispose();
                m_pcBitmap = null;
            }
            m_pcBitmap = new Bitmap((Int32)pcWidth.CurValue, (Int32)pcHeight.CurValue, m_enBitmapPixelFormat);

            // Set Standard Palette in Mono8 Format
            if (PixelFormat.Format8bppIndexed == m_enBitmapPixelFormat)
            {
                ColorPalette palette = m_pcBitmap.Palette;
                for (int i = 0; i < palette.Entries.Length; i++)
                {
                    palette.Entries[i] = Color.FromArgb(i, i, i);
                }
                m_pcBitmap.Palette = palette;
            }

            AutoChangeMapSize();


            return CErrorDefine.MV_OK;
        }
        float centerX = 0.5f;
        float centerY = 0.5f;
        bool isDragging = false;
        public void ReceiveThreadProcess()
        {
            CFrameout pcFrameInfo = new CFrameout();
            CPixelConvertParam pcConvertParam = new CPixelConvertParam();
            CDisplayFrameInfo pcDisplayInfo = new CDisplayFrameInfo();
            CRotateImageParam rotateParam = new CRotateImageParam();

            int nRet = CErrorDefine.MV_OK;

            while (m_bGrabbing)
            {
                nRet = m_MyCamera.GetImageBuffer(ref pcFrameInfo, 1000);
                if (CErrorDefine.MV_OK == nRet)
                {
        
                    lock (BufForDriverLock)
                    {
                        //// 🔄 ROTATE IMAGE: Rotate pcFrameInfo.Image by 90 degrees
                        //if (rotatePos != 0)
                        //{
                        //    rotateParam.InImage = pcFrameInfo.Image;
                        //    if (rotatePos == 1)
                        //        rotateParam.RotationAngle = MV_IMG_ROTATION_ANGLE.MV_IMAGE_ROTATE_90;
                        //    else if (rotatePos == 2)
                        //        rotateParam.RotationAngle = MV_IMG_ROTATION_ANGLE.MV_IMAGE_ROTATE_180;
                        //    else if (rotatePos == 3)
                        //        rotateParam.RotationAngle = MV_IMG_ROTATION_ANGLE.MV_IMAGE_ROTATE_270;

                        //    nRet = m_MyCamera.RotateImage(ref rotateParam);
                        //    if (nRet != CErrorDefine.MV_OK)
                        //    {
                        //        ShowErrorMsg("RotateImage failed", nRet);
                        //        continue; // Skip this frame
                        //    }

                        //    //CImage rotatedImage = rotateParam.OutImage;
                        //    pcFrameInfo.Image = rotateParam.OutImage;

                        //    //pcConvertParam.OutImage = rotateParam.OutImage;
                        //}

                        m_pcImgForDriver = pcFrameInfo.Image.Clone() as CImage;
                        m_pcImgSpecInfo = pcFrameInfo.FrameSpec;

                        pcConvertParam.InImage = pcFrameInfo.Image;
                        if (PixelFormat.Format8bppIndexed == m_pcBitmap.PixelFormat)
                        {
                            pcConvertParam.OutImage.PixelType = MvGvspPixelType.PixelType_Gvsp_Mono8;
                            m_MyCamera.ConvertPixelType(ref pcConvertParam);
                        }
                        else
                        {
                            pcConvertParam.OutImage.PixelType = MvGvspPixelType.PixelType_Gvsp_BGR8_Packed;
                            m_MyCamera.ConvertPixelType(ref pcConvertParam);
                        }

                        // Save Bitmap Data
                        BitmapData m_pcBitmapData = m_pcBitmap.LockBits(new Rectangle(0, 0, pcConvertParam.InImage.Width, pcConvertParam.InImage.Height), ImageLockMode.ReadWrite, m_pcBitmap.PixelFormat);
                        Marshal.Copy(pcConvertParam.OutImage.ImageData, 0, m_pcBitmapData.Scan0, (Int32)pcConvertParam.OutImage.ImageData.Length);
                        m_pcBitmap.UnlockBits(m_pcBitmapData);
                    }
  
                    pcDisplayInfo.WindowHandle = pictureBox1.Handle;
                    pcDisplayInfo.Image = pcFrameInfo.Image;
                    if (isShowPoint)
                    {
                        var camera = m_MyCamera;

                        CIntValue pnlWidth = new CIntValue();
                        int nRet2 = m_MyCamera.GetIntValue("Width", ref pnlWidth);
                        if (CErrorDefine.MV_OK != nRet2)
                        {
                            ShowErrorMsg("Get Width Info Fail!", nRet2);
                            return;
                        }

                        // Get Iamge Height
                        CIntValue pnlHeight = new CIntValue();
                        nRet2 = m_MyCamera.GetIntValue("Height", ref pnlHeight);
                        if (CErrorDefine.MV_OK != nRet2)
                        {
                            ShowErrorMsg("Get Height Info Fail!", nRet2);
                            return;
                        }

                        // Create CCircleArea object
                        CCircleArea circleArea = new CCircleArea();

                        CLinesArea linesArea = new CLinesArea();

                        float r1 = 10f / (Int32)pnlWidth.CurValue;
                        float r2 = 10f / (Int32)pnlHeight.CurValue;

                        // Set center point using MvCamCtrl.NET.CPoint
                        circleArea.CenterPoint = new MvCamCtrl.NET.CPoint();
                        circleArea.CenterPoint.X = centerX;  // Center X (relative coordinates [0, 1.0])
                        circleArea.CenterPoint.Y = centerY;  // Center Y (relative coordinates [0, 1.0])

                        // Set radii (relative to image size [0, 1.0])
                        circleArea.R1 = r1;  // Width radius
                        circleArea.R2 = r2;  // Height radius

                        // Set color
                        circleArea.Color = new MvCamCtrl.NET.CColor(); // Make sure to initialize the color object
                        circleArea.Color.Red = 247f / 255f;    // ≈ 0.9686
                        circleArea.Color.Green = 105f / 255f;  // ≈ 0.4118
                        circleArea.Color.Blue = 0f;            // ≈ 0.0
                        circleArea.Color.Alpha = 1.0f;         // Full opacity

                        // Set line width
                        circleArea.LineWidth = 2;

                        // Draw the circle
                        int result = camera.DrawCircle(ref circleArea);
                        DrawCrossLines(m_MyCamera, (Int32)pnlWidth.CurValue, (Int32)pnlHeight.CurValue);
                        // Check result
                        if (result == 0) // MV_OK
                        {
                            //Console.WriteLine("Circle drawn successfully");
                        }
                        else
                        {
                            Console.WriteLine($"Error drawing circle: {result}");
                        }
                       
                    }
     

                    m_MyCamera.DisplayOneFrame(ref pcDisplayInfo);
                    m_MyCamera.FreeImageBuffer(ref pcFrameInfo);
                }
                else
                {
                    if (MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON == m_enTriggerMode)
                    {
                        Thread.Sleep(5);
                    }
                }
            }
        }
        void DrawCrossLines(MvCamCtrl.NET.CCamera camera, int width, int height)
        {
            float cx = centerX;
            float cy = centerY;
            float lenX = 42f / width; // size of large crosshair
            float gapX = 10f / width; // space from center circle
            float lenY = 42f / height;
            float gapY = 10f / height;


            void DrawLine(float x1, float y1, float x2, float y2, uint lineWidth)
            {
                var line = new CLinesArea
                {
                    LineWidth = lineWidth,
                    Color = new CColor { Red = 247f / 255f, Green = 105f / 255f, Blue = 0.0f, Alpha = 1.0f },
                    StartPoint = new CPoint { X = x1, Y = y1 },
                    EndPoint = new CPoint { X = x2, Y = y2 }
                };
                camera.DrawLines(ref line);
            }


            DrawLine(cx - lenX, cy, cx - gapX, cy, 2);
            DrawLine(cx + gapX, cy, cx + lenX, cy, 2);
            DrawLine(cx, cy - lenY, cx, cy - gapY, 2);
            DrawLine(cx, cy + gapY, cx, cy + lenY, 2);


            DrawLine(0.0f, cy, cx - lenX, cy, 1);
            DrawLine(cx + lenX, cy, 1.0f, cy, 1);
            DrawLine(cx, 0.0f, cx, cy - lenY, 1);
            DrawLine(cx, cy + lenY, cx, 1.0f, 1);
        }


        //public void ReceiveThreadProcess()
        //{
        //    CFrameout pcFrameInfo = new CFrameout();
        //    CPixelConvertParam pcConvertParam = new CPixelConvertParam();
        //    CDisplayFrameInfo pcDisplayInfo = new CDisplayFrameInfo();
        //    int nRet = CErrorDefine.MV_OK;

        //    while (m_bGrabbing)
        //    {
        //        nRet = m_MyCamera.GetImageBuffer(ref pcFrameInfo, 1000);
        //        if (CErrorDefine.MV_OK == nRet)
        //        {
        //            // 保存图像数据用于保存图像文件
        //            lock (BufForDriverLock)
        //            {
        //                m_pcImgForDriver = pcFrameInfo.Image.Clone() as CImage;
        //                m_pcImgSpecInfo = pcFrameInfo.FrameSpec;

        //                pcConvertParam.InImage = pcFrameInfo.Image;
        //                if (PixelFormat.Format8bppIndexed == m_pcBitmap.PixelFormat)
        //                {
        //                    pcConvertParam.OutImage.PixelType = MvGvspPixelType.PixelType_Gvsp_Mono8;
        //                    m_MyCamera.ConvertPixelType(ref pcConvertParam);
        //                }
        //                else
        //                {
        //                    pcConvertParam.OutImage.PixelType = MvGvspPixelType.PixelType_Gvsp_BGR8_Packed;
        //                    m_MyCamera.ConvertPixelType(ref pcConvertParam);
        //                }

        //                // Save Bitmap Data
        //                BitmapData m_pcBitmapData = m_pcBitmap.LockBits(new Rectangle(0, 0, pcConvertParam.InImage.Width, pcConvertParam.InImage.Height), ImageLockMode.ReadWrite, m_pcBitmap.PixelFormat);
        //                Marshal.Copy(pcConvertParam.OutImage.ImageData, 0, m_pcBitmapData.Scan0, (Int32)pcConvertParam.OutImage.ImageData.Length);
        //                m_pcBitmap.UnlockBits(m_pcBitmapData);
        //            }

        //            // 渲染图像数据
        //            pcDisplayInfo.WindowHandle = pictureBox1.Handle;
        //            pcDisplayInfo.Image = pcFrameInfo.Image;
        //            m_MyCamera.DisplayOneFrame(ref pcDisplayInfo);

        //            m_MyCamera.FreeImageBuffer(ref pcFrameInfo);
        //        }
        //        else
        //        {
        //            if (MV_CAM_TRIGGER_MODE.MV_TRIGGER_MODE_ON == m_enTriggerMode)
        //            {
        //                Thread.Sleep(5);
        //            }
        //        }
        //    }
        //}
        private void Form1_FormClosing(object sender, FormClosingEventArgs e)
        {
            if (m_bGrabbing == true)
            {
                m_bGrabbing = false;
                m_hReceiveThread.Join();
            }

            // Close Device
            m_MyCamera.CloseDevice();
            m_MyCamera.DestroyHandle();
        }

        private void BtnConn_MouseEnter(object sender, EventArgs e)
        {
            if (isCamConn)
                return;
            BtnConn.Image = Properties.Resources.icon_connect_orange;
        }

        private void BtnConn_MouseLeave(object sender, EventArgs e)
        {
            if (isCamConn)
                return;
            BtnConn.Image = Properties.Resources.icon_connect_mid_gray;

        }

        private void BtnAcq_MouseEnter(object sender, EventArgs e)
        {
            if (!isCamConn)
                return;
            if (m_bGrabbing)
                BtnAcq.Image = Properties.Resources.icon_stop_orange;
            else
                BtnAcq.Image = Properties.Resources.icon_play_orange;
        }

        private void BtnAcq_MouseLeave(object sender, EventArgs e)
        {
            if (!isCamConn)
                return;
            if (m_bGrabbing)
                BtnAcq.Image = Properties.Resources.icon_stop_mid_gray;
            else
                BtnAcq.Image = Properties.Resources.icon_start_mid_gray;
        }

        private void btnStartGrab_MouseEnter(object sender, EventArgs e)
        {
            if (!isCamConn)
                return;
            if (m_bGrabbing)
                btnStartGrab.Image = Properties.Resources.icon_stop_orange;
            else
                btnStartGrab.Image = Properties.Resources.icon_play_orange;
        }

        private void btnStartGrab_MouseLeave(object sender, EventArgs e)
        {
            if (!isCamConn)
                return;
            //btnStartGrab.Image = m_bGrabbing ? Properties.Resources.icon_play_orange : Properties.Resources.icon_play;
            if (m_bGrabbing)
                btnStartGrab.Image = Properties.Resources.icon_stop;
            else
                btnStartGrab.Image = Properties.Resources.icon_play;

        }

        private void button1_Click(object sender, EventArgs e)
        {
            if (false == m_bGrabbing)
            {
                ShowErrorMsg("Not Start Grabbing", 0);
                return;
            }

            CSaveImgToFileParam stSaveFileParam = new CSaveImgToFileParam();
            lock (BufForDriverLock)
            {
                if (m_pcImgForDriver.FrameLen == 0)
                {
                    ShowErrorMsg("Save Png Fail!", 0);
                    return;
                }
                stSaveFileParam.ImageType = MV_SAVE_IAMGE_TYPE.MV_IMAGE_PNG;
                stSaveFileParam.Image = m_pcImgForDriver;
                stSaveFileParam.Quality = 8;
                stSaveFileParam.MethodValue = 2;
                stSaveFileParam.ImagePath = "Image_w" + stSaveFileParam.Image.Width.ToString() + "_h" + stSaveFileParam.Image.Height.ToString() + "_fn" + m_pcImgSpecInfo.FrameNum.ToString() + ".png";
                int nRet = m_MyCamera.SaveImageToFile(ref stSaveFileParam);
                if (CErrorDefine.MV_OK != nRet)
                {
                    ShowErrorMsg("Save Png Fail!", nRet);
                    return;
                }
            }

            ShowErrorMsg("Save Succeed!", 0);
        }

        #region PLC
        SerialPort sp_main = new SerialPort();
        private void ConnectToPLC()
        {
            // Connect to device
            sp_main.DataBits = 8;
            sp_main.StopBits = StopBits.One;
            sp_main.Parity = Parity.Even;
            sp_main.BaudRate = 115200;
            //sp_main.DataReceived += SerialPort_DataReceived;
            try
            {
                // Connect with HOTLINK
                sp_main.PortName = "COM5";
                sp_main.Open();
                sp_main.Write("CR\r");

            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error connecting to PLC: {ex.Message}", "Connection Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void OnbitMRHotLink(string bitAddress)
        {
            try
            {
                sp_main.Write("WR" + " " + "MR" + bitAddress + " " + "1" + "\r");
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error reading and from device: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
        private void OffbitMRHotLink(string bitAddress)
        {
            try
            {
                sp_main.Write("WR" + " " + "MR" + bitAddress + " " + "0" + "\r");
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"Error reading and from device: {ex.Message}", "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }




        #endregion
        private Point? clickedPoint = null;
        private int circleRadius = 50; // You can change this
        private Size originalFrameSize = new Size(1280, 1024);


        private void UpdateLiveImage(Bitmap frame)
        {
            if (clickedPoint.HasValue)
            {
                Bitmap editableFrame = frame.Clone(
                    new Rectangle(0, 0, frame.Width, frame.Height),
                    PixelFormat.Format24bppRgb);

                float scaleX = (float)editableFrame.Width / pictureBox1.Width;
                float scaleY = (float)editableFrame.Height / pictureBox1.Height;

                int centerX = (int)(clickedPoint.Value.X * scaleX);
                int centerY = (int)(clickedPoint.Value.Y * scaleY);

                using (Graphics g = Graphics.FromImage(editableFrame))
                {
                    using (Pen pen = new Pen(Color.FromArgb(247, 105, 0), 10))
                    {
                        int lineLength = 20;
                        int gap = 5;
                        int circleRadius = 5;

                        // Draw central circle
                        g.DrawEllipse(pen,
                            centerX - circleRadius,
                            centerY - circleRadius,
                            circleRadius * 2,
                            circleRadius * 2);

                        // Horizontal lines
                        g.DrawLine(pen, centerX - lineLength - gap, centerY, centerX - gap, centerY); // left
                        g.DrawLine(pen, centerX + gap, centerY, centerX + lineLength + gap, centerY); // right

                        // Vertical lines
                        g.DrawLine(pen, centerX, centerY - lineLength - gap, centerX, centerY - gap); // top
                        g.DrawLine(pen, centerX, centerY + gap, centerX, centerY + lineLength + gap); // bottom
                    }
                }

                pictureBox1.Image = editableFrame;
            }
            else
            {
                pictureBox1.Image = frame; // fallback to original image
            }
        }


        private void BtnSaveBmp_Click(object sender, EventArgs e)
        {
            if (false == m_bGrabbing)
            {
                ShowErrorMsg("Not Start Grabbing", 0);
                return;
            }

            CSaveImgToFileParam stSaveFileParam = new CSaveImgToFileParam();

            lock (BufForDriverLock)
            {
                if (m_pcImgForDriver.FrameLen == 0)
                {
                    ShowErrorMsg("Save Bmp Fail!", 0);
                    return;
                }
                stSaveFileParam.ImageType = MV_SAVE_IAMGE_TYPE.MV_IMAGE_BMP;
                stSaveFileParam.Image = m_pcImgForDriver;
                stSaveFileParam.MethodValue = 2;
                stSaveFileParam.ImagePath = "Image_w" + stSaveFileParam.Image.Width.ToString() + "_h" + stSaveFileParam.Image.Height.ToString() + "_fn" + m_pcImgSpecInfo.FrameNum.ToString() + ".bmp";
                int nRet = m_MyCamera.SaveImageToFile(ref stSaveFileParam);
                if (CErrorDefine.MV_OK != nRet)
                {
                    ShowErrorMsg("Save Bmp Fail!", nRet);
                    return;
                }
            }

            ShowErrorMsg("Save Succeed!", 0);
        }

        private void BtnSaveBmp_MouseEnter(object sender, EventArgs e)
        {
            if (!m_bGrabbing)
                return;
            BtnSaveBmp.Image = Properties.Resources.icon_camera_orange;
        }

        private void BtnSaveBmp_MouseLeave(object sender, EventArgs e)
        {
            if (!m_bGrabbing)
                return;
            BtnSaveBmp.Image = Properties.Resources.icon_camera;
        }

        private void BtnShowPoint_MouseEnter(object sender, EventArgs e)
        {
            if (!m_bGrabbing)
                return;
            if (isShowPoint)
                return;
            BtnShowPoint.Image = Properties.Resources.icon_show_cross_line_orange;
        }

        private void BtnShowPoint_MouseLeave(object sender, EventArgs e)
        {
            if (!m_bGrabbing)
                return;
            if (isShowPoint)
                return;
            BtnShowPoint.Image = Properties.Resources.icon_show_cross_line;
        }

        private void BtnShowPoint_Click(object sender, EventArgs e)
        {
            if (!m_bGrabbing)
                return;
            isShowPoint = !isShowPoint;
            if (isShowPoint)
                BtnShowPoint.Image = Properties.Resources.icon_show_cross_line_orange;
            else
                BtnShowPoint.Image = Properties.Resources.icon_show_cross_line;
        }

        private void dsM_Button3_Click(object sender, EventArgs e)
        {
            ConnectToPLC();
        }

        private void BtnUpHight_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("300");
        }

        private void BtnUpHight_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("300");
        }

        private void BtnDownHight_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("301");
        }

        private void BtnDownHight_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("301");
        }

        private void BtnRightHight_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("100");
        }

        private void BtnRightHight_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("100");

        }

        private void BtnLeftHight_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("101");
        }

        private void BtnLeftHight_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("101");
        }


        private void pictureBox1_MouseClick(object sender, MouseEventArgs e)
        {
            clickedPoint = e.Location;
        }

        private void AutoChangeMapSize()
        {
            CIntValue pnlWidth = new CIntValue();
            int nRet2 = m_MyCamera.GetIntValue("Width", ref pnlWidth);
            if (CErrorDefine.MV_OK != nRet2)
            {
                ShowErrorMsg("Get Width Info Fail!", nRet2);
                return;
            }

            // Get Iamge Height
            CIntValue pnlHeight = new CIntValue();
            nRet2 = m_MyCamera.GetIntValue("Height", ref pnlHeight);
            if (CErrorDefine.MV_OK != nRet2)
            {
                ShowErrorMsg("Get Height Info Fail!", nRet2);
                return;
            }

            ChangeMapSize((Int32)pnlWidth.CurValue, (Int32)pnlHeight.CurValue);

        }

        public void ChangeMapSize(int baseWidth, int baseHeight)
        {
            int margin = 20;
            int minSize = 100;
            //int side = Math.Min(this.ClientSize.Width, this.ClientSize.Height) - margin;
            //side = Math.Max(side, minSize);

            //XYMap.Size = new Size(side, side);
            //XYMap.Location = new Point((this.ClientSize.Width - side) / 2, (this.ClientSize.Height - side) / 2);
            // available space inside the form after the margin
            if (baseWidth == 0 || baseHeight == 0)
                return;

            int availW = PnlCamView.Width - margin;
            int availH = PnlCamView.Height - margin;

            // scale factor that keeps the whole control visible
            float scale = Math.Min(
                (float)availW / baseWidth,
                (float)availH / baseHeight);

            // enforce an absolute minimum, if desired
            float minScale = Math.Max(
                (float)minSize / baseWidth,
                (float)minSize / baseHeight);

            scale = Math.Max(scale, minScale);

            // final size that preserves the original aspect ratio
            int newW = (int)(baseWidth * scale);
            int newH = (int)(baseHeight * scale);

            pictureBox1.Size = new Size(newW, newH);
            pictureBox1.Location = new Point(
                (PnlCamView.Width - newW) / 2,
                (PnlCamView.Height - newH) / 2);

        }

        private void textBox2_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                int nRet = m_MyCamera.SetIntValue("Height", int.Parse(textBox2.Text));
                if (nRet != CErrorDefine.MV_OK)
                {
                    ShowErrorMsg("Set Height Fail!", nRet);
                }
            }
        }
        private void textBox1_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (e.KeyChar == (char)Keys.Return)
            {
                int nRet = m_MyCamera.SetIntValue("Width", int.Parse(textBox1.Text));
                if (nRet != CErrorDefine.MV_OK)
                {
                    ShowErrorMsg("Set Width Fail!", nRet);
                }
            }
        }

        private void PnlCamView_Resize(object sender, EventArgs e)
        {
            if (!isCamConn)
                return;
            bool nRet = m_MyCamera.IsDeviceConnected();
            if (!nRet)
                return;
            AutoChangeMapSize();
        }

        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            int imgWidth = pictureBox1.Width;
            int imgHeight = pictureBox1.Height;

            float px = centerX * imgWidth;
            float py = centerY * imgHeight;

            float dx = e.X - px;
            float dy = e.Y - py;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);
            Cursor = Cursors.Hand;

            if (distance < 20)
            {
                isDragging = true;
            }
        }

        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            int imgWidth = pictureBox1.Width;
            int imgHeight = pictureBox1.Height;

            float px = centerX * imgWidth;
            float py = centerY * imgHeight;

            float dx = e.X - px;
            float dy = e.Y - py;
            float distance = (float)Math.Sqrt(dx * dx + dy * dy);

            if (isDragging)
            {
                centerX = (float)e.X / imgWidth;
                centerY = (float)e.Y / imgHeight;
            }

            if (distance < 20)
            {
                pictureBox1.Cursor = Cursors.Hand;
            }
            else
            {
                pictureBox1.Cursor = Cursors.Default;
            }
        }


        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
            Cursor = Cursors.Default;

        }

        private void BtnOri_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("400");
        }

        private void BtnOri_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("400");
        }

        private void BtnZUp_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("200");
        }

        private void BtnZUp_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("200");
        }

        private void BtnZDown_MouseDown(object sender, MouseEventArgs e)
        {
            OnbitMRHotLink("201");
        }

        private void BtnZDown_MouseUp(object sender, MouseEventArgs e)
        {
            OffbitMRHotLink("201");
        }


        private void tBXYSpeed_ValueChanged(object sender, EventArgs e)
        {
            float currentSpeed = ((tBXYSpeed.Value / (float)100 * (40 - 1)) + 1);
            if (sp_main.IsOpen)
            {
                sp_main.DiscardInBuffer();
                string Jog = "";
                Jog = "WR " + "CM" + "8818" + ".L" + " " + currentSpeed * 2500 + "\r";
                sp_main.Write(Jog);
                Jog = "WR " + "CM" + "8898" + ".L" + " " + currentSpeed * 2500 + "\r";
                sp_main.Write(Jog);

            }
        }

        private void tBZSpeed_ValueChanged(object sender, EventArgs e)
        {
            float currentSpeed = ((tBZSpeed.Value / (float)100 * (15 - 1)) + 1);
            if (sp_main.IsOpen)
            {
                sp_main.DiscardInBuffer();
                string Jog = "";
                Jog = "WR " + "CM" + "8858" + ".L" + " " + currentSpeed * 2500 + "\r";
                sp_main.Write(Jog);

            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (sp_main.IsOpen)
            {
                string cmd = "RD MR503\r";
                sp_main.Write(cmd);
                string response = sp_main.ReadLine().Trim();  // Should return something like "1"
                sp_main.Write(cmd);
                response = sp_main.ReadLine().Trim();
                textBox5.Text = response;
            }
        }
        int rotatePos = 0;
        private void dsM_Button1_Click(object sender, EventArgs e)
        {
            if (rotatePos < 3)
                rotatePos++;
            else
                rotatePos = 0;

        }
    }
}
