using CommunityToolkit.Mvvm.ComponentModel;

namespace MouseTest3D
{
    /// <summary>
    /// 运行时间类
    /// </summary>
    public partial class TimeRun : ObservableObject
    {
        /// <summary>
        /// 已开始标志
        /// </summary>
        [ObservableProperty]
        private bool _started = false;

        /// <summary>
        /// 已结束标志
        /// </summary>
        [ObservableProperty]
        private bool _ended = false;


        /// <summary>
        /// 开始时间
        /// </summary>
        private DateTime _timeStart = DateTime.MinValue;
        /// 开始时间
        /// </summary>
        public DateTime TimeStart
        {
            get
            {
                return _timeStart;
            }
            set
            {
                _timeStart = value;
                OnPropertyChanged(nameof(TimeStart));
                OnPropertyChanged(nameof(TimeFromStart));
                OnPropertyChanged(nameof(TimeFromStartSec));
            }
        }
        /// <summary>
        /// 已开始时长（span）
        /// </summary>
        public TimeSpan TimeFromStart
        {
            get
            {
                if (Started && (!Ended))
                    return (DateTime.Now - TimeStart);
                else if (Started && Ended)
                    return (TimeEnd - TimeStart);
                else
                    return TimeSpan.Zero ;
            }
        }
        /// <summary>
        /// 已开始时长（s）
        /// </summary>
        public double TimeFromStartSec
        {
            get
            {
                if(Started&&(!Ended) )
                    return (DateTime.Now - TimeStart).TotalSeconds;
                else if (Started && Ended)
                    return (TimeEnd - TimeStart).TotalSeconds;
                else 
                    return 0;
            }
        }


        /// <summary>
        /// 结束时间
        /// </summary>
        [ObservableProperty]
        private DateTime _timeEnd = DateTime.MinValue;


        /// <summary>
        /// 复位
        /// </summary>
        public void Reset()
        {
            Started = false;
            Ended = false;
            TimeStart = DateTime.MinValue;
            TimeEnd = DateTime.MinValue;
        }


        /// <summary>
        /// 更新时间
        /// </summary>
        public void Update()
        {
            OnPropertyChanged(nameof(TimeFromStart));
            OnPropertyChanged(nameof(TimeFromStartSec));
        }

        /// <summary>
        /// 开始
        /// </summary>
        public void Start()
        {
            Started = true;
            Ended = false;
            TimeStart = DateTime.Now;
            TimeEnd = DateTime.Now;
            Update();
        }

        /// <summary>
        /// 结束
        /// </summary>
        public void Stop()
        {
            Ended = true;
            TimeEnd= DateTime.Now;
        }
    }
}