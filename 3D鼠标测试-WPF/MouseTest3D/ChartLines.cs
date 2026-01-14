#region << 版 本 注 释 >>
/*************************************************************************************
 * 版权所有：元邦科技  保留所有权利。
 * 公司名称：元邦科技有限公司
 * 创 建 者：HaoZhengqiang
 * 电子邮箱：88129312@qq.com
 * 创建时间：2024/9/26 9:11:55
 * 版    本：V1.0.0
 * 描    述：
 * ===================================================================================
 * 历史更新记录
 * 版    本：V
 * 修改时间：
 * 修 改 人：
 * 修改内容：
**************************************************************************************/
#endregion 

using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using System.Collections.ObjectModel;
using System.Windows;
using LiveChartsCore;
using LiveChartsCore.SkiaSharpView;
using LiveChartsCore.SkiaSharpView.Painting;
using LiveChartsCore.Measure;
using LiveChartsCore.Kernel.Sketches;
using SkiaSharp;
using LiveChartsCore.SkiaSharpView.Painting.Effects;
using LiveChartsCore.Defaults;
using System.Drawing;
using System.Windows.Media.Media3D;
using System.Windows.Shapes;


namespace MouseTest3D
{
    /// <summary>
    /// 用LiveChart2绘制曲线
    /// </summary>
    public partial class ChartLines : ObservableObject
    {
        #region 属性

        /// <summary>
        /// 曲线图组
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<ISeries> _lines= new ObservableCollection<ISeries>();


        /// <summary>
        /// 曲线数据列表
        /// </summary>
        private ObservableCollection<ObservableCollection<ObservablePoint>> lineValueList = new ObservableCollection<ObservableCollection<ObservablePoint>>();


        /// <summary>
        /// X坐标轴
        /// </summary>
        [ObservableProperty]
        private Axis[] _xAxis = new Axis[]
        {
            new Axis
            {
                Name = "时间",
                NameTextSize = 14,
                TextSize = 12,
                SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
                    {
                        StrokeThickness = 1,
                        PathEffect = new DashEffect(new float[] { 2, 2 })
                    }
             }
        };


        /// <summary>
        /// Y坐标轴
        /// </summary>
        [ObservableProperty]
        private Axis[] _yAxis =
        {
            new Axis
            {
                    Name = "Angle",
                    NameTextSize = 14,
                    TextSize = 12,
                    NamePaint = new SolidColorPaint(SKColors.Black),
                    LabelsPaint = new SolidColorPaint(SKColors.Black),
                    SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
                    {
                        StrokeThickness = 1,
                        PathEffect = new DashEffect(new float[] { 2, 2 })
                    }
                }
        };


        /// <summary>
        /// 曲线最大点数
        /// </summary>
        private int _pointsQty = 2000;
        /// <summary>
        /// 曲线最大点数
        /// </summary>
        public int PointsQty
        {
            get { return _pointsQty; }
            set
            {
                if(value>=100)
                    _pointsQty = value;
                OnPropertyChanged(nameof(PointsQty));
            }
        }


        /// <summary>
        /// X轴最小值
        /// </summary>
        [ObservableProperty]
        private double _xMin = 0;


        /// <summary>
        /// X轴最大值
        /// </summary>
        [ObservableProperty]
        private double _xMax = 1;


        /// <summary>
        /// X轴长度
        /// </summary>
        [ObservableProperty]
        private double _xLen = 1;


        /// <summary>
        /// Y轴最小值列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<double> _yMinList = new ObservableCollection<double>() { 0};


        /// <summary>
        /// Y轴最大值列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<double> _yMaxList = new ObservableCollection<double>() { 10 };


        /// <summary>
        /// Y轴长度列表
        /// </summary>
        [ObservableProperty]
        private ObservableCollection<double> _yLenList = new ObservableCollection<double>() { 10 };


        /// <summary>
        /// 缩放模式
        /// </summary>
        private ChartZoomMode _zoomModeSelected = new ChartZoomMode();
        public ChartZoomMode ZoomModeSelected
        {
            get { return _zoomModeSelected; }
            set
            {
                _zoomModeSelected = value;
                OnPropertyChanged(nameof(ZoomModeSelected));
                if (ZoomModeSelected.Name == "自动缩放")
                {
                    XAxis[0].MinLimit = null;
                    XAxis[0].MaxLimit = null;
                    foreach (var axis in YAxis)
                    {
                        axis.MinLimit = null;
                        axis.MaxLimit = null;
                    }
                }
            }
        }


        /// <summary>
        /// 缩放模式列表
        /// </summary>
        [ObservableProperty]
        private List<ChartZoomMode> _zoomModeList = new List<ChartZoomMode>()
        {
            new ChartZoomMode() {Name="禁止手动缩放",Mode=ZoomAndPanMode.None},
            new ChartZoomMode() {Name="自动缩放",Mode=ZoomAndPanMode.Both},
            new ChartZoomMode() {Name="自动缩放X",Mode=ZoomAndPanMode.PanX},
            new ChartZoomMode() {Name="整体缩放平移",Mode=ZoomAndPanMode.Both},
            new ChartZoomMode() {Name="X轴平移",Mode=ZoomAndPanMode.PanX},
            new ChartZoomMode() {Name="X轴缩放",Mode=ZoomAndPanMode.ZoomX},
            new ChartZoomMode() {Name="X轴缩放平移",Mode=ZoomAndPanMode.X},
            new ChartZoomMode() {Name="Y轴平移",Mode=ZoomAndPanMode.PanY},
            new ChartZoomMode() {Name="Y轴缩放",Mode=ZoomAndPanMode.ZoomY},
            new ChartZoomMode() {Name="Y轴缩放平移",Mode=ZoomAndPanMode.Y}
        };


        /// <summary>
        /// Y轴颜色列表
        /// </summary>
        public SKColor[] yAxisColors = { SKColors.Black, SKColors.Red, SKColors.Blue, SKColors.Green };




        #endregion



        #region 方法

        /// <summary>
        /// 设置Y轴坐标
        /// </summary>
        /// <param name="num">Y轴数量</param>
        /// <param name="name">坐标轴标题</param>
        /// <param name="color">颜色</param>
        public void SetYAxis(int num, string[] name, SKColor[] color)
        {
            try
            {
                if (name != null && color != null && num == name.Count() && num == color.Count())
                {
                    YMinList.Clear();
                    YMaxList.Clear();
                    YLenList.Clear();
                    for (int i = 0; i < num; i++)
                    {
                        YMinList.Add(0);
                        YMaxList.Add(10);
                        YLenList.Add(10);
                    }

                    YAxis = new Axis[num];
                    Axis newAxis1 = new Axis
                    {
                        Name = name[0],
                        NameTextSize = 14,
                        TextSize = 12,
                        NamePaint = new SolidColorPaint(color[0]),
                        LabelsPaint = new SolidColorPaint(color[0]),
                        SeparatorsPaint = new SolidColorPaint(SKColors.LightGray)
                        {
                            StrokeThickness = 1,
                            PathEffect = new DashEffect(new float[] { 2, 2 })
                        },
                    };
                    YAxis[0] = newAxis1;

                    for (int i = 1; i < num; i++)
                    {
                        Axis newAxis = new Axis
                        {
                            Name = name[i],
                            NameTextSize = 14,
                            TextSize = 12,
                            NamePaint = new SolidColorPaint(color[i]),
                            LabelsPaint = new SolidColorPaint(color[i]),
                            Position = AxisPosition.End,
                        };
                        YAxis[i] = newAxis;
                    }

                }
            }
            catch (Exception e)
            {
                throw;
            }
        }


        /// <summary>
        /// 绘图初始化
        /// </summary>
        public void ChartInit(List<ISeries> lineListIn)
        {
            try
            {
                XMin = 0;
                XLen = 1000;
                XMax = XMin + XLen;
                for (int i = 0; i < YMinList.Count; i++)
                    YMinList[i] = 0;
                for (int i = 0; i < YMaxList.Count; i++)
                    YMaxList[i] = 100;
                for (int i = 0; i < YLenList.Count; i++)
                    YLenList[i] = 100;

                foreach (var lineValues in lineValueList) 
                    lineValueList.Clear();
                lineValueList.Clear();
                Lines.Clear();  

                foreach (var line in lineListIn)
                {
                    ObservableCollection<ObservablePoint> values= new ObservableCollection<ObservablePoint>();
                    lineValueList.Add(values);
                    line.Values = values;
                   Lines.Add(line);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        /// <summary>
        /// 曲线添加数据点
        /// </summary>
        /// <param name="lineId">曲线id，从0开始</param>
        /// <param name="point">需要添加的数据点</param>
        public void AddLinePoint(int lineId,ObservablePoint point)
        {
            try
            {
                lineValueList[lineId].Add(point);
                while (lineValueList[lineId].Count > PointsQty)
                    lineValueList[lineId].RemoveAt(0);
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        /// <summary>
        /// 曲线添加数据点
        /// </summary>
        public void AddLinePoints(int lineId, List<ObservablePoint> pointList)
        {
            try
            {
                foreach (var point in pointList)
                    lineValueList[lineId].Add(point);

                while (lineValueList[lineId].Count > PointsQty)
                    lineValueList[lineId].RemoveAt(0);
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
        public void ClearChart()
        {
            try
            {
                foreach (var values in lineValueList)
                    values.Clear();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.ToString());
            }
        }


        /// <summary>
        /// 分析窗口模式
        /// </summary>
        private void CheckMode()
        {
            //if (AutoCompress)   //自动收缩
            //{
            //    ZoomingMode = ZoomingOptions.None;
            //    ShowMode = 1;
            //}
            //else if (ZoomTotal) //整体缩放
            //{
            //    ZoomingMode = ZoomingOptions.Xy;
            //    ShowMode = 2;
            //}
            //else if (ZoomX) //缩放X轴
            //{
            //    ZoomingMode = ZoomingOptions.X;
            //    ShowMode = 3;
            //}
            //else if (ZoomY) //缩放Y轴
            //{
            //    ZoomingMode = ZoomingOptions.Y;
            //    ShowMode = 4;
            //}
            //else  //滑动窗口
            //{
            //    ZoomingMode = ZoomingOptions.None;
            //    ShowMode = 5;
            //}
        }


        /// <summary>
        /// 更新曲线坐标轴范围
        /// </summary>
        /// <param name="sender"></param>
        private void UpdateChartAxis()
        {
            //try
            //{
            //    //曲线显示模式
            //    switch (ShowMode)
            //    {
            //        case 1:
            //            XMax = TimeFromRun.TimeFromStartSec;
            //            XLen = (double)Lines[0].Values.Count * Period_PositionCMD_ms * 1.05 / 1000;
            //            XMin = XMax - XLen;
            //            YMin = -35;
            //            YMax = 35;
            //            YLen = YMax - YMin;
            //            break;

            //        case 2: //滚轮整体缩放
            //            ZoomingMode = ZoomingOptions.Xy;
            //            break;

            //        case 3: //滚轮缩放X轴
            //            ZoomingMode = ZoomingOptions.X;
            //            break;

            //        case 4: //滚轮缩放Y轴
            //            ZoomingMode = ZoomingOptions.Y;
            //            break;

            //        case 5: //滑动窗口
            //        default:
            //            ZoomingMode = ZoomingOptions.None;
            //            XMax = TimeFromRun.TimeFromStartSec;
            //            XLen = (double)WinWidth;
            //            XMin = XMax - XLen;
            //            YMin = -35;
            //            YMax = 35;
            //            YLen = YMax - YMin;
            //            break;
            //    }              
            //}
            //catch (Exception ex)
            //{
            //    MessageBox.Show(ex.ToString());
            //}
        }

        #endregion

    }


    /// <summary>
    /// 曲线视图缩放模式
    /// </summary>
    public partial class ChartZoomMode : ObservableObject
    {
        [ObservableProperty]
        private string _name = "整体缩放";

        /// <summary>
        /// 缩放模式
        /// </summary>
        [ObservableProperty]
        ZoomAndPanMode _mode = ZoomAndPanMode.Both;
    }
}