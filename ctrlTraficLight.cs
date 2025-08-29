using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Threading;
using System.Windows.Forms;
using Trafic_Light_Project.Properties;


namespace Trafic_Light_Project
{
    
    public partial class ctrlTraficLight : UserControl
    {
        public enum LightEnum { Red=0, Orange=1,Green=2}
        private LightEnum _CurrentLight = LightEnum.Red;

        private int _RedTime = 10;
        private int _OrangeTime = 3;
        private int _GreenTime = 10;

        public class TraficLightEventArgs : EventArgs
        {
            public LightEnum CurrentLight { get; }
            public int LightDuration { get; }

            public TraficLightEventArgs(LightEnum CurrentLight, int LightDuration)
            {
                this.CurrentLight = CurrentLight;
                this.LightDuration = LightDuration;
            }
        }

        public event EventHandler<TraficLightEventArgs> RedLightOn;

        public void RaiseRedLightOn()
        {
            RaiseRedLightOn(new TraficLightEventArgs(_CurrentLight, _RedTime));
        }
        protected virtual void RaiseRedLightOn(TraficLightEventArgs e)
        {
            RedLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> RedLightOff;

        public void RaiseRedLightOff()
        {
            RaiseRedLightOff(new TraficLightEventArgs(_CurrentLight, _RedTime));
        }
        protected virtual void RaiseRedLightOff(TraficLightEventArgs e)
        {
            RedLightOn?.Invoke(this, e);
        }


        public event EventHandler<TraficLightEventArgs> OrangeLightOn;

        public void RaiseOrangeLightOn()
        {
            RaiseOrangeLightOn(new TraficLightEventArgs(_CurrentLight, _OrangeTime));
        }
        protected virtual void RaiseOrangeLightOn(TraficLightEventArgs e)
        {
            OrangeLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> OrangeLightOff;

        public void RaiseOrangeLightOff()
        {
            RaiseOrangeLightOff(new TraficLightEventArgs(_CurrentLight, _OrangeTime));
        }
        protected virtual void RaiseOrangeLightOff(TraficLightEventArgs e)
        {
            OrangeLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> GreenLightOn;

        public void RaiseGreenLightOn()
        {
            RaiseGreenLightOn(new TraficLightEventArgs(_CurrentLight,_GreenTime));
        }
        protected virtual void RaiseGreenLightOn(TraficLightEventArgs e)
        {
            GreenLightOn?.Invoke(this, e);
        }

        public event EventHandler<TraficLightEventArgs> GreenLightOff;

        public void RaiseGreenLightOff()
        {
            RaiseGreenLightOff(new TraficLightEventArgs(_CurrentLight, _GreenTime));
        }
        protected virtual void RaiseGreenLightOff(TraficLightEventArgs e)
        {
            GreenLightOn?.Invoke(this, e);
        }

        public LightEnum CurrentLight
        {
            get { return _CurrentLight; }

            set
            {
                _CurrentLight = value;
                switch (_CurrentLight)
                {
                    case LightEnum.Red:
                        pictureBox1.Image = Properties.Resources.Red;
                        lblTimer.ForeColor = Color.Red;
                        break;
                    case LightEnum.Orange:
                        pictureBox1.Image = Properties.Resources.Orange;
                        lblTimer.ForeColor = Color.Orange;
                        break;
                    case LightEnum.Green:
                        pictureBox1.Image = Properties.Resources.Green;
                        lblTimer.ForeColor = Color.Green;
                        break;
                    default:
                        lblTimer.ForeColor = Color.Red;
                        break;
                }

            }

        }

        private int _CurrentCountDownValue;

        public int RedTime
        {
            get
            {
                return _RedTime;
            }
            set
            {
                _RedTime = value;
            }
        }

        public int GreenTime
        {
            get
            {
                return _GreenTime;
            }

            set
            {
                _RedTime= value;
            }
        }

        public int OrangeTime
        {
            get
            {
                return _OrangeTime;
            }
            set
            {
                _OrangeTime = value;
            }
        }


        public int GetCurrentTime()
        {
            switch(_CurrentLight)
            {
                case LightEnum.Orange:
                    return OrangeTime;
                case LightEnum.Green:
                    return GreenTime;
                case LightEnum.Red:
                    return RedTime;
                default:
                    return RedTime;
            }

        }

        public void Start()
        {
            _CurrentCountDownValue = GetCurrentTime();
            timer1.Start();
        }

        public void Stop()
        {
            timer1.Stop();
        }



        public ctrlTraficLight()
        {
            InitializeComponent();
        }

        private byte Counter =0;

        private void ctrlTraficLight_Load(object sender, EventArgs e)
        {

        }



        private void timer1_Tick(object sender, EventArgs e)
        {
           
            lblTimer.Text = _CurrentCountDownValue.ToString();
            if(_CurrentCountDownValue == 0)
            {
                _ChangeLight();
            }
            else
            {
                --_CurrentCountDownValue;
            }


        }

        LightEnum _LightAfterOrangeGreenOrRed;

        private void _ChangeLight()
        {
            switch(_CurrentLight)
            {
                case LightEnum.Red:
                    _LightAfterOrangeGreenOrRed = LightEnum.Green;
                    CurrentLight = LightEnum.Orange;
                    _CurrentCountDownValue = OrangeTime;
                    lblTimer.Text = _CurrentCountDownValue.ToString();
                    RaiseOrangeLightOn();
                    break;

                case LightEnum.Orange:
                    if(_LightAfterOrangeGreenOrRed == LightEnum.Green)
                    {
                        CurrentLight = LightEnum.Green;
                        _CurrentCountDownValue = GreenTime;
                        lblTimer.Text = _CurrentCountDownValue.ToString();
                        RaiseGreenLightOn();
                    }
                    else
                    {
                        CurrentLight = LightEnum.Red;
                        _CurrentCountDownValue = RedTime;
                        lblTimer.Text = _CurrentCountDownValue.ToString();
                        RaiseRedLightOn();
                    }
                    break;
                    case LightEnum.Green:
                    _LightAfterOrangeGreenOrRed = LightEnum.Red;
                    CurrentLight = LightEnum.Orange;
                    _CurrentCountDownValue = OrangeTime;
                    lblTimer.Text = _CurrentCountDownValue.ToString();
                    RaiseOrangeLightOn();
                    break;

                default:
                    pictureBox1.Image = Resources.Red;
                    break;
            }
        }
    }
}
