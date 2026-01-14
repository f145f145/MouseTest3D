using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using CommunityToolkit.Mvvm.Messaging;
using System.Windows;
using System.ComponentModel;
using System.Windows.Threading;
using HidApi;
using System;
using LiveChartsCore.Defaults;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore;
using SkiaSharp;
using System.Diagnostics;


namespace MouseTest3D
{
    public partial class MainViewModel : ObservableValidator
    {
        public MainViewModel()
        {
            if (DesignerProperties.GetIsInDesignMode(new DependencyObject()))
               return;
            readTimer = new System.Threading.Timer(ReadTimerCallBack, null, -1, 50);
            ChartInit();
        //    chartTimer = new System.Threading.Timer(UpdateChart, null, -1, 50);

        }

        #region 属性

        /// <summary>
        /// 按钮1
        /// </summary>
        [ObservableProperty]
        private bool _button1 = false;

        /// <summary>
        /// 按钮2
        /// </summary>
        [ObservableProperty]
        private bool _button2 = false;

        /// <summary>
        /// 数据byte0
        /// </summary>
        [ObservableProperty]
        private byte _dataByte00 = 0;

        /// <summary>
        /// 数据byte1
        /// </summary>
        [ObservableProperty]
        private byte _dataByte01 = 0;

        /// <summary>
        /// 数据byte2
        /// </summary>
        [ObservableProperty]
        private byte _dataByte02 = 0;

        /// <summary>
        /// 数据byte3
        /// </summary>
        [ObservableProperty]
        private byte _dataByte03 = 0;

        /// <summary>
        /// 数据byte4
        /// </summary>
        [ObservableProperty]
        private byte _dataByte04 = 0;

        /// <summary>
        /// 数据byte5
        /// </summary>
        [ObservableProperty]
        private byte _dataByte05 = 0;

        /// <summary>
        /// 数据byte6
        /// </summary>
        [ObservableProperty]
        private byte _dataByte06 = 0;

        /// <summary>
        /// 数据byte7
        /// </summary>
        [ObservableProperty]
        private byte _dataByte07 = 0;

        /// <summary>
        /// 数据short01
        /// </summary>
        [ObservableProperty]
        private short _dataShort01 = 0;

        /// <summary>
        /// 数据short02
        /// </summary>
        [ObservableProperty]
        private short _dataShort02 = 0;

        /// <summary>
        /// 数据short03
        /// </summary>
        [ObservableProperty]
        private short _dataShort03 = 0;

        /// <summary>
        /// 数据short04
        /// </summary>
        [ObservableProperty]
        private short _dataShort04 = 0;

        /// <summary>
        /// 数据short05
        /// </summary>
        [ObservableProperty]
        private short _dataShort05 = 0;

        /// <summary>
        /// 数据short06
        /// </summary>
        [ObservableProperty]
        private short _dataShort06 = 0;


        /// <summary>
        /// X轴
        /// </summary>
        [ObservableProperty]
        private double _dataX = 0;


        /// <summary>
        /// Y轴
        /// </summary>
        [ObservableProperty]
        private double _dataY = 0;


        /// <summary>
        /// Z轴
        /// </summary>
        [ObservableProperty]
        private double _dataZ = 0;


        /// <summary>
        /// RX轴
        /// </summary>
        [ObservableProperty]
        private double _dataRX = 0;


        /// <summary>
        /// RY轴
        /// </summary>
        [ObservableProperty]
        private double _dataRY = 0;


        /// <summary>
        /// RZ轴
        /// </summary>
        [ObservableProperty]
        private double _dataRZ = 0;
        #endregion

        #region 通信控制
        #region 相关属性

        /// <summary>
        /// 死区大小
        /// </summary>
        [ObservableProperty]
        private int _deadZone = 100;


        /// <summary>
        /// X轴反向
        /// </summary>
        [ObservableProperty]
        private bool _reverseX = false;


        /// <summary>
        /// Y轴反向
        /// </summary>
        [ObservableProperty]
        private bool _reverseY = false;


        /// <summary>
        /// Z轴反向
        /// </summary>
        [ObservableProperty]
        private bool _reverseZ = false;
        #endregion

        #region 通信状态参数

        /// <summary>
        /// 已启动通讯
        /// </summary>
        private bool _commStarted = false;
        /// <summary>
        /// 已启动通讯
        /// </summary>
        public bool CommStarted
        {
            get
            {
                return _commStarted;
            }
            set
            {
                _commStarted = value;
                if (_commStarted)
                {
                    CommTime.Reset();
                    CommTime.Start();
                    CommBtnWZ = "关闭通信";
                }
                else
                {
                    CommTime.Stop();
                    CommBtnWZ = "开启通信";
                }
                OnPropertyChanged("CommStarted");
                OnPropertyChanged("CommStoped");
                OnPropertyChanged("CommBtnWZ");
            }
        }
        /// <summary>
        /// 已启动通讯
        /// </summary>
        public bool CommStoped
        {
            get
            {
                return !_commStarted;
            }
        }

        /// <summary>
        /// 已启动通讯WZ
        /// </summary>
        private string _commBtnWZ = "启动通信";
        /// <summary>
        /// 已启动通讯WZ
        /// </summary>
        public string CommBtnWZ
        {
            get
            {
                return _commBtnWZ;
            }
            private set
            {
                _commBtnWZ = value;
                OnPropertyChanged("CommBtnWZ");
            }
        }


        /// <summary>
        /// 通讯时间
        /// </summary>
        [ObservableProperty]
        private TimeRun _commTime = new TimeRun();

        #endregion

        /// <summary>
        /// 定时器
        /// </summary>
        private Timer readTimer;

        private static object readTimerlock = new object();
        private static bool isBusy = false;

        Device mouse ;

        /// <summary>
        /// 按钮
        /// </summary>
        [RelayCommand]
        public async void ReadBtn(string cmd)
        {
            if (cmd == "start")
            {
                mouse = new Device(0x256F, 0xC635);

                Thread.Sleep(100);
                LineChart_Byte01.ClearChart();
                LineChart_Byte02.ClearChart();
                LineChart_Byte03.ClearChart();
                LineChart_Short01.ClearChart();
                Thread.Sleep(100);

                CommStarted = true;
                readTimer.Change(0, 20);   //开通信定时器
            }
            else
            {
                readTimer.Change(-1, 20);   //关通信定时器
                CommStarted = false;
            }

        }

        /// <summary>
        /// 定时器回调
        /// </summary>
        /// <param name="sender"></param>
        private void ReadTimerCallBack(object? obj)
        {
            lock (readTimerlock)
            {
                if (isBusy)
                    return;
                isBusy = true;
            }
            try
            {
                ReadOnlySpan<byte> buf;

                // 读取设备输入
                buf = mouse.Read(64);

                DataByte00 = buf[0];
                DataByte01 = buf[1];
                DataByte02 = buf[2];
                DataByte03 = buf[3];
                DataByte04 = buf[4];
                DataByte05 = buf[5];
                DataByte06 = buf[6];

                short tempData1, tempData2;
                short dirX = (short)(ReverseX ? 1 : (-1));
                short dirY = (short)(ReverseY ? 1 : (-1));
                short dirZ = (short)(ReverseZ ? 1 : (-1));
                switch (buf[0])
                {
                    case 1:     //平移
                        tempData1 = (short)((buf[2] << 8) | buf[1]);
                        if (tempData1 < -DeadZone)
                            tempData2 = (short)(tempData1 + DeadZone);
                        else if (tempData1 > DeadZone)
                            tempData2 = (short)(tempData1 - DeadZone);
                        else
                            tempData2 = 0;
                        DataShort01 = (short)(tempData2 * dirX);

                        tempData1 = (short)((buf[4] << 8) | buf[3]);
                        if (tempData1 < -DeadZone)
                            tempData2 = (short)(tempData1 + DeadZone);
                        else if (tempData1 > DeadZone)
                            tempData2 = (short)(tempData1 - DeadZone);
                        else
                            tempData2 = 0;
                        DataShort02 = (short)(tempData2 * dirY);

                        tempData1 = (short)((buf[6] << 8) | buf[5]);
                        if (tempData1 < -DeadZone)
                            tempData2 = (short)(tempData1 + DeadZone);
                        else if (tempData1 > DeadZone)
                            tempData2 = (short)(tempData1 - DeadZone);
                        else
                            tempData2 = 0;
                        DataShort03 = (short)(tempData2 * dirZ);

                        DataX = (double)DataShort01 / (350.0 - DeadZone);
                        DataY = (double)DataShort02 / (350.0 - DeadZone);
                        DataZ = (double)DataShort03 / (350.0 - DeadZone);

                        break;

                    case 2:      //旋转
                        tempData1 = (short)((buf[2] << 8) | buf[1]);
                        if (tempData1 < -100)
                            tempData2 = (short)(tempData1 + 100);
                        else if (tempData1 > 100)
                            tempData2 = (short)(tempData1 - 100);
                        else
                            tempData2 = 0;
                        DataShort04 = (short)(tempData2 * dirX);

                        tempData1 = (short)((buf[4] << 8) | buf[3]);
                        if (tempData1 < -100)
                            tempData2 = (short)(tempData1 + 100);
                        else if (tempData1 > 100)
                            tempData2 = (short)(tempData1 - 100);
                        else
                            tempData2 = 0;
                        DataShort05 = (short)(tempData2 * dirY);

                        tempData1 = (short)((buf[6] << 8) | buf[5]);
                        if (tempData1 < -100)
                            tempData2 = (short)(tempData1 + 100);
                        else if (tempData1 > 100)
                            tempData2 = (short)(tempData1 - 100);
                        else
                            tempData2 = 0;
                        DataShort06 = (short)(tempData2 * dirZ);

                        DataRX = (double)DataShort04 / (350.0 - DeadZone);
                        DataRY = (double)DataShort05 / (350.0 - DeadZone);
                        DataRZ = (double)DataShort06 / (350.0 - DeadZone);
                        break;

                    case 3:     //按钮
                        if ((buf[1] == 1) || (buf[1] == 3))
                            Button1 = true;
                        else Button1 = false;
                        if ((buf[1] == 2) || (buf[1] == 3))
                            Button2 = true;
                        else Button2 = false;
                        break;
                }


                //// 归一化到[-1, 1]范围（3D Connexion典型输出范围±32768）
                //float x = (float)raw_x / 32768.0f;
                //float y = (float)raw_y / 32768.0f;
                //float z = (float)raw_z / 32768.0f;
                //float rx = (float)raw_rx / 32768.0f;
                //float ry = (float)raw_ry / 32768.0f;
                //float rz = (float)raw_rz / 32768.0f;

                //// 输出原始值和归一化值（用于调试）
                //// printf("Raw: X:%6" PRId16 " Y:%6" PRId16 " Z:%6" PRId16 
                ////     " RX:%6" PRId16 " RY:%6" PRId16 " RZ:%6" PRId16 "\n",
                ////     raw_x, raw_y, raw_z, raw_rx, raw_ry, raw_rz);

                //// 调用模拟机器人移动函数
                //// move_robot(x, y, z, rx, ry, rz);
                UpdateChart();
                DoEvents();
            }
            catch (PlatformNotSupportedException ex)
            {
                Trace.WriteLine(ex.ToString());
            }
            isBusy = false;
        }

        #endregion


        #region 曲线图绘制

        /// <summary>
        /// byte曲线组1绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Byte01 = new ChartLines();

        /// <summary>
        /// byte曲线组2绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Byte02 = new ChartLines();

        /// <summary>
        /// byte曲线组3绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Byte03 = new ChartLines();

        /// <summary>
        /// short曲线组1绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Short01 = new ChartLines();

        /// <summary>
        /// short曲线组2绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Short02 = new ChartLines();

        /// <summary>
        /// short曲线组2绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Short03 = new ChartLines();

        /// <summary>
        /// short曲线组4绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Short04 = new ChartLines();

        /// <summary>
        /// short曲线组5绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Short05 = new ChartLines();

        /// <summary>
        /// short曲线组6绘图
        /// </summary>
        [ObservableProperty]
        private ChartLines _lineChart_Short06 = new ChartLines();
        /// <summary>
        /// 曲线更新定时器
        /// </summary>
        private Timer chartTimer;

        /// <summary>
        /// 绘图初始化
        /// </summary>
        private void ChartInit()
        {
            try
            {
                #region Byte01-02

                //byte曲线图
                int axisNum_Byte01 = 1;
                string[] axisName_Byte01 = { "反馈" };
                SKColor[] axisColor_Byte01 = { SKColors.Black };

                LineChart_Byte01.SetYAxis(axisNum_Byte01, axisName_Byte01, axisColor_Byte01);
                LineChart_Byte01.YAxis[0].MaxLimit = 260;
                LineChart_Byte01.YAxis[0].MinLimit = -5;
                List<ISeries> lineList_Byte01 = new List<ISeries>();
                //byte01曲线
                LineSeries<ObservablePoint> line_Byte01 = new LineSeries<ObservablePoint>
                {
                    Name = "byte01",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Byte01.Add(line_Byte01);
                //byte02曲线
                LineSeries<ObservablePoint> line_Byte02 = new LineSeries<ObservablePoint>
                {
                    Name = "byte02",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Red, 1),      //红色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Byte01.Add(line_Byte02);
                LineChart_Byte01.ChartInit(lineList_Byte01);
                LineChart_Byte01.ZoomModeSelected = LineChart_Byte01.ZoomModeList[1];

                #endregion

                #region Byte02-03

                //byte曲线图
                int axisNum_Byte02 = 1;
                string[] axisName_Byte02 = { "反馈" };
                SKColor[] axisColor_Byte02 = { SKColors.Black };

                LineChart_Byte02.SetYAxis(axisNum_Byte02, axisName_Byte02, axisColor_Byte02);
                LineChart_Byte02.YAxis[0].MaxLimit = 260;
                LineChart_Byte02.YAxis[0].MinLimit = -5;
                List<ISeries> lineList_Byte02 = new List<ISeries>();
                //byte01曲线
                LineSeries<ObservablePoint> line_Byte03 = new LineSeries<ObservablePoint>
                {
                    Name = "byte03",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Byte02.Add(line_Byte03);
                //byte02曲线
                LineSeries<ObservablePoint> line_Byte04 = new LineSeries<ObservablePoint>
                {
                    Name = "byte04",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Red, 1),      //红色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Byte02.Add(line_Byte04);
                LineChart_Byte02.ChartInit(lineList_Byte02);
                LineChart_Byte02.ZoomModeSelected = LineChart_Byte02.ZoomModeList[1];

                #endregion

                #region Byte05-06

                //byte曲线图
                int axisNum_Byte03 = 1;
                string[] axisName_Byte03 = { "反馈" };
                SKColor[] axisColor_Byte03 = { SKColors.Black };

                LineChart_Byte03.SetYAxis(axisNum_Byte03, axisName_Byte03, axisColor_Byte03);
                LineChart_Byte03.YAxis[0].MaxLimit = 260;
                LineChart_Byte03.YAxis[0].MinLimit = -5;
                List<ISeries> lineList_Byte03 = new List<ISeries>();
                //byte01曲线
                LineSeries<ObservablePoint> line_Byte05 = new LineSeries<ObservablePoint>
                {
                    Name = "byte05",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Byte03.Add(line_Byte05);
                //byte02曲线
                LineSeries<ObservablePoint> line_Byte06 = new LineSeries<ObservablePoint>
                {
                    Name = "byte06",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Red, 1),      //红色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Byte03.Add(line_Byte06);
                LineChart_Byte03.ChartInit(lineList_Byte03);
                LineChart_Byte03.ZoomModeSelected = LineChart_Byte03.ZoomModeList[1];

                #endregion

                #region short1

                //byte曲线图
                int axisNum_Short1 = 1;
                string[] axisName_Short1 = { "反馈" };
                SKColor[] axisColor_Short1 = { SKColors.Black };

                LineChart_Short01.SetYAxis(axisNum_Short1, axisName_Short1, axisColor_Short1);
                LineChart_Short01.YAxis[0].MaxLimit = short.MaxValue;
                LineChart_Short01.YAxis[0].MinLimit = short.MinValue;
                List<ISeries> lineList_Short1 = new List<ISeries>();
                //Short01曲线
                LineSeries<ObservablePoint> line_Short01 = new LineSeries<ObservablePoint>
                {
                    Name = "Short01",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Short1.Add(line_Short01);
             
                LineChart_Short01.ChartInit(lineList_Short1);
                LineChart_Short01.ZoomModeSelected = LineChart_Short01.ZoomModeList[1];

                #endregion

                #region short2

                //byte曲线图
                int axisNum_Short2 = 1;
                string[] axisName_Short2 = { "反馈" };
                SKColor[] axisColor_Short2 = { SKColors.Black };

                LineChart_Short02.SetYAxis(axisNum_Short2, axisName_Short2, axisColor_Short2);
                LineChart_Short02.YAxis[0].MaxLimit = short.MaxValue;
                LineChart_Short02.YAxis[0].MinLimit = short.MinValue;
                List<ISeries> lineList_Short2 = new List<ISeries>();
                //Short01曲线
                LineSeries<ObservablePoint> line_Short02 = new LineSeries<ObservablePoint>
                {
                    Name = "Short02",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Short2.Add(line_Short02);
             
                LineChart_Short02.ChartInit(lineList_Short2);
                LineChart_Short02.ZoomModeSelected = LineChart_Short02.ZoomModeList[1];

                #endregion

                #region short3

                //byte曲线图
                int axisNum_Short3 = 1;
                string[] axisName_Short3 = { "反馈" };
                SKColor[] axisColor_Short3 = { SKColors.Black };

                LineChart_Short03.SetYAxis(axisNum_Short3, axisName_Short3, axisColor_Short3);
                LineChart_Short03.YAxis[0].MaxLimit = short.MaxValue;
                LineChart_Short03.YAxis[0].MinLimit = short.MinValue;
                List<ISeries> lineList_Short3 = new List<ISeries>();
                //Short01曲线
                LineSeries<ObservablePoint> line_Short03 = new LineSeries<ObservablePoint>
                {
                    Name = "Short03",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Short3.Add(line_Short03);
              
                LineChart_Short03.ChartInit(lineList_Short3);
                LineChart_Short03.ZoomModeSelected = LineChart_Short03.ZoomModeList[1];

                #endregion

                #region short4

                //byte曲线图
                int axisNum_Short4 = 1;
                string[] axisName_Short4 = { "反馈" };
                SKColor[] axisColor_Short4 = { SKColors.Black };

                LineChart_Short04.SetYAxis(axisNum_Short4, axisName_Short4, axisColor_Short4);
                LineChart_Short04.YAxis[0].MaxLimit = short.MaxValue;
                LineChart_Short04.YAxis[0].MinLimit = short.MinValue;
                List<ISeries> lineList_Short4 = new List<ISeries>();
                //Short01曲线
                LineSeries<ObservablePoint> line_Short04 = new LineSeries<ObservablePoint>
                {
                    Name = "Short04",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Short4.Add(line_Short04);

                LineChart_Short04.ChartInit(lineList_Short4);
                LineChart_Short04.ZoomModeSelected = LineChart_Short04.ZoomModeList[1];

                #endregion

                #region Short5

                //byte曲线图
                int axisNum_Short5 = 1;
                string[] axisName_Short5 = { "反馈" };
                SKColor[] axisColor_Short5 = { SKColors.Black };

                LineChart_Short05.SetYAxis(axisNum_Short5, axisName_Short5, axisColor_Short5);
                LineChart_Short05.YAxis[0].MaxLimit = short.MaxValue;
                LineChart_Short05.YAxis[0].MinLimit = short.MinValue;
                List<ISeries> lineList_Short5 = new List<ISeries>();
                //Short01曲线
                LineSeries<ObservablePoint> line_Short05 = new LineSeries<ObservablePoint>
                {
                    Name = "Short05",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Short5.Add(line_Short05);

                LineChart_Short05.ChartInit(lineList_Short5);
                LineChart_Short05.ZoomModeSelected = LineChart_Short05.ZoomModeList[1];

                #endregion

                #region Short6

                //byte曲线图
                int axisNum_Short6 = 1;
                string[] axisName_Short6 = { "反馈" };
                SKColor[] axisColor_Short6 = { SKColors.Black };

                LineChart_Short06.SetYAxis(axisNum_Short6, axisName_Short6, axisColor_Short6);
                LineChart_Short06.YAxis[0].MaxLimit = short.MaxValue;
                LineChart_Short06.YAxis[0].MinLimit = short.MinValue;
                List<ISeries> lineList_Short6 = new List<ISeries>();
                //Short01曲线
                LineSeries<ObservablePoint> line_Short06 = new LineSeries<ObservablePoint>
                {
                    Name = "Short06",
                    Fill = null,
                    Stroke = new SolidColorPaint(SKColors.Black, 1),      //黑色
                    GeometryFill = null,
                    GeometryStroke = null,
                    LineSmoothness = 0,
                    DataLabelsSize = 12,
                    ScalesYAt = 0
                };
                lineList_Short6.Add(line_Short06);

                LineChart_Short06.ChartInit(lineList_Short6);
                LineChart_Short06.ZoomModeSelected = LineChart_Short06.ZoomModeList[1];

                #endregion

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        /// <summary>
        /// 更新曲线
        /// </summary>
        /// <param name="sender"></param>
        private void UpdateChart()
        {
            try
            {
                //    #region byte
                //    ObservablePoint pointByte01 = new ObservablePoint(CommTime.TimeFromStartSec, DataByte01);
                //    LineChart_Byte01.AddLinePoint(0, pointByte01);
                //    ObservablePoint pointByte02 = new ObservablePoint(CommTime.TimeFromStartSec, DataByte02);
                //    LineChart_Byte01.AddLinePoint(1, pointByte02);

                //    ObservablePoint pointByte03 = new ObservablePoint(CommTime.TimeFromStartSec, DataByte03);
                //    LineChart_Byte02.AddLinePoint(0, pointByte03);
                //    ObservablePoint pointByte04 = new ObservablePoint(CommTime.TimeFromStartSec, DataByte04);
                //    LineChart_Byte02.AddLinePoint(1, pointByte04);

                //    ObservablePoint pointByte05 = new ObservablePoint(CommTime.TimeFromStartSec, DataByte05);
                //    LineChart_Byte03.AddLinePoint(0, pointByte05);
                //    ObservablePoint pointByte06 = new ObservablePoint(CommTime.TimeFromStartSec, DataByte06);
                //    LineChart_Byte03.AddLinePoint(1, pointByte06);
                //    #endregion

                #region short
                ObservablePoint pointShort01 = new ObservablePoint(CommTime.TimeFromStartSec, DataX);
                LineChart_Short01.AddLinePoint(0, pointShort01);
                ObservablePoint pointShort02 = new ObservablePoint(CommTime.TimeFromStartSec, DataY);
                LineChart_Short02.AddLinePoint(0, pointShort02);
                ObservablePoint pointShort03 = new ObservablePoint(CommTime.TimeFromStartSec, DataZ);
                LineChart_Short03.AddLinePoint(0, pointShort03);
                #endregion

                #region short
                ObservablePoint pointShort04 = new ObservablePoint(CommTime.TimeFromStartSec, DataRX);
                LineChart_Short04.AddLinePoint(0, pointShort04);
                ObservablePoint pointShort05 = new ObservablePoint(CommTime.TimeFromStartSec, DataRY);
                LineChart_Short05.AddLinePoint(0, pointShort05);
                ObservablePoint pointShort06 = new ObservablePoint(CommTime.TimeFromStartSec, DataRZ);
                LineChart_Short06.AddLinePoint(0, pointShort06);
                #endregion

                DoEvents();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        /// <summary>
        /// 清空曲线
        /// </summary>

        [RelayCommand]
        public void ClearChart(string cmd)
        {
            try
            {
                LineChart_Byte01.ClearChart();
                LineChart_Byte02.ClearChart();
                LineChart_Byte03.ClearChart();
                LineChart_Short01.ClearChart();
                LineChart_Short02.ClearChart();
                LineChart_Short03.ClearChart();
                LineChart_Short04.ClearChart();
                LineChart_Short05.ClearChart();
                LineChart_Short06.ClearChart();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }

        #endregion

        public void DoEvents()
        {
            DispatcherFrame frame = new DispatcherFrame();
            Dispatcher.CurrentDispatcher.BeginInvoke(DispatcherPriority.Background,
                new DispatcherOperationCallback(ExitFrames), frame);
            Dispatcher.PushFrame(frame);
        }

        public object ExitFrames(object f)
        {
            ((DispatcherFrame)f).Continue = false;

            return null;
        }
    }

}