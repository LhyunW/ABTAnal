using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Data;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Drawing.Drawing2D;
using System.Runtime.InteropServices.WindowsRuntime;
//using MinTech.Device.ZIM; //pse

#region Bode Data Convert 사용 안함 (참고용)
namespace mzTestBench
{
    public partial class mtBodeGraph : UserControl
    {
        public enum BODETYPE
        {
            Z_Impedance,
            Theta
        };
        

        // ---------------------------------------------------
        // Properties
        // ---------------------------------------------------
        #region
        private BODETYPE pBoDEtype = BODETYPE.Z_Impedance;
        [Category("MinTech Attributes")]
        public BODETYPE mtBodeType
        {
            get { return pBoDEtype; }
            set
            {
                pBoDEtype = value;
                this.Invalidate();
            }
        }

        private Color pBackcolor = Color.Transparent;
        [Category("MinTech Attributes")]
        public Color mtGraphBackgroundColor
        {
            get { return pBackcolor; }
            set
            {
                pBackcolor = value;
                this.Invalidate();
            }
        }

        private double maxfreq = 4000.0; //pse
        [Category("MinTech Attributes")]
        public double mtMaxFrequency
        {
            get { return maxfreq; }
            set
            {
                maxfreq = value;
            }
        }

        public struct mtCoordValues
        {
            public double minY;
            public double maxY;

            public mtCoordValues(double pminY, double pmaxY)
            {
                minY = pminY;
                maxY = pmaxY;
            }
        }

        private mtCoordValues m_coordZImpe = new mtCoordValues(0.001, 0.1);
        [Category("MinTech Attributes")]
        public double mtCoordZImpMinY
        {
            get { return m_coordZImpe.minY; }
            set { m_coordZImpe.minY = value; }
        }
        public double mtCoordZImpMaxY
        {
            get { return m_coordZImpe.maxY; }
            set { m_coordZImpe.maxY = value; }
        }

        private mtCoordValues m_coordTheta = new mtCoordValues(0, 25);
        [Category("MinTech Attributes")]
        public double mtCoordThetaMinY
        {
            get { return m_coordTheta.minY; }
            set { m_coordTheta.minY = value; }
        }
        public double mtCoordThetaMaxY
        {
            get { return m_coordTheta.maxY; }
            set { m_coordTheta.maxY = value; }
        }


        private bool m_enableAutoScaling = false;
        [Category("MinTech Attributes")]
        public bool mtEnableAutoScaling
        {
            get { return m_enableAutoScaling; }
            set
            {
                m_enableAutoScaling = value;
                this.Invalidate();
            }
        }
        #endregion

        private double minZimpe = 0.004;
        private double maxZimpe = 0.007;
        private double minZimpeY = 0.001;
        private double maxZimpeY = 0.1;
        private int DepthZimpe = -3;  // 0.001 --> -3


        private double mzyDisp = 0.001;
        private double exp_add = 3;


        private double minTheta = -2.0;      // min value
        private double maxTheta = 34.0;      // max value
        private double minThetaY = -25.0;     // min value for coords
        private double maxThetaY = 50.0;     // max value for coords

        //aakk,
        private double avgZimpe = 0.0;
        private double avgTheta = 0.0;

        private int OneTickY = 25;
        private double CoordSub = 12.5; // coordsub = onetickY / 2;

        private struct StruBode
        {
            public double freq;
            public double Zimpe;
            public double Theta;

            public StruBode(double f1, double z2, double t3)
            {
                freq = f1;
                Zimpe = z2;
                Theta = t3;
            }
        }

        private const int MAX_Graph = 50;
        public Color[] GraphLineColor = new Color[MAX_Graph];
        private int mtActiveGraphIndex = 0;
        public int MtActiveGraphIndex
        {
            get { return mtActiveGraphIndex; }
            set
            {
                mtActiveGraphIndex = value;
                for (int i = 0; i < MAX_Graph; i++)
                {
                    GraphLineColor[i] = Color.Gray;
                }
                GraphLineColor[mtActiveGraphIndex] = Color.Blue;                
            }
        }

        private int mtActivePointIndex = 0;
        public int MtActivePointIndex
        {
            get { return mtActivePointIndex; }
            set { mtActivePointIndex = value; }
        }

        private List<StruBode>[] BodeList = new List<StruBode>[MAX_Graph];
        public List<PointF>[] sPointXY = new List<PointF>[MAX_Graph];
        public GraphicsPath[] sPathXY = new GraphicsPath[MAX_Graph];

        public mtBodeGraph()
        {
            InitializeComponent();

            // ------------------------------------------------------
            // DoubleBuffer
            // ------------------------------------------------------
            this.SetStyle(ControlStyles.AllPaintingInWmPaint, true);
            this.SetStyle(ControlStyles.OptimizedDoubleBuffer, true);
            this.UpdateStyles();

            for (int i = 0; i < MAX_Graph; i++)
            {
                BodeList[i] = new List<StruBode>();

                sPointXY[i] = new List<PointF>();
                sPathXY[i] = new GraphicsPath();
                GraphLineColor[i] = Color.Gray;
            }
            GraphLineColor[mtActiveGraphIndex] = Color.Blue;

            SetDefaultList();
        }

        // ----------------------------------------------------------
        // Manage List
        // ----------------------------------------------------------
        public void ClearLists()
        {
            for (int i = 0; i < MAX_Graph; i++)
            {
                if (BodeList[i] != null) BodeList[i].Clear();
                if (sPointXY[i] != null) sPointXY[i].Clear();

                if (sPathXY[i] != null) sPathXY[i].Reset();     //aakk

                GraphLineColor[i] = Color.Gray;
            }

            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > MAX_Graph) mtActiveGraphIndex = 0;
            GraphLineColor[mtActiveGraphIndex] = Color.Blue;
            this.Invalidate();

        }

        public void RemoveList(int listindex)
        {
            if (BodeList[listindex] != null) BodeList[listindex].Clear();
            if (sPointXY[listindex] != null) sPointXY[listindex].Clear();

            if (sPathXY[listindex] != null) sPathXY[listindex].Reset();     //aakk
            GraphLineColor[listindex] = Color.Gray;
        }

        public void SetDefaultList()
        {
            mtActiveGraphIndex = 0;

            BodeList[0].Clear();            
            BodeList[0].Add(new StruBode(1000, 0.00491038, 33.78876555));
            BodeList[0].Add(new StruBode(680, 0.004392236, 22.74837695));
            BodeList[0].Add(new StruBode(460, 0.004207435, 13.16326178));
            BodeList[0].Add(new StruBode(320, 0.004210867, 6.436258308));
            BodeList[0].Add(new StruBode(220, 0.004303583, 1.561733902));
            BodeList[0].Add(new StruBode(150, 0.004446266, -1.858236318));
            BodeList[0].Add(new StruBode(100, 0.004622021, -4.235679133));
            BodeList[0].Add(new StruBode(68, 0.004792157, -5.703426317));
            BodeList[0].Add(new StruBode(46, 0.004988833, -6.372815888));
            BodeList[0].Add(new StruBode(32, 0.005164279, -6.783042297));
            BodeList[0].Add(new StruBode(22, 0.005356567, -7.086015516));
            BodeList[0].Add(new StruBode(15, 0.005560328, -7.049154247));
            BodeList[0].Add(new StruBode(10, 0.005764021, -6.798889677));
            BodeList[0].Add(new StruBode(6.8, 0.005984611, -5.909483914));
            BodeList[0].Add(new StruBode(4.6, 0.006127255, -4.958760035));
            BodeList[0].Add(new StruBode(3.2, 0.006246006, -4.004019792));
            BodeList[0].Add(new StruBode(2.2, 0.006306623, -3.200261139));
            BodeList[0].Add(new StruBode(1.5, 0.006365273, -2.566014519));
            BodeList[0].Add(new StruBode(1, 0.006405007, -2.094259779));

            BodeList[1].Clear();
            BodeList[1].Add(new StruBode(1000, 0.00601038, 41.78876555));
            BodeList[1].Add(new StruBode(680, 0.005692236, 29.74837695));
            BodeList[1].Add(new StruBode(460, 0.005707435, 20.46326178));
            BodeList[1].Add(new StruBode(320, 0.005710867, 13.436258308));
            BodeList[1].Add(new StruBode(220, 0.005803583, 6.561733902));
            BodeList[1].Add(new StruBode(150, 0.005946266, 4.858236318));
            BodeList[1].Add(new StruBode(100, 0.005922021, 1.235679133));
            BodeList[1].Add(new StruBode(68, 0.006092157,  0.703426317));
            BodeList[1].Add(new StruBode(46, 0.006288833, -1.372815888));
            BodeList[1].Add(new StruBode(32, 0.006264279, -2.783042297));
            BodeList[1].Add(new StruBode(22, 0.006556567, -3.086015516));
            BodeList[1].Add(new StruBode(15, 0.006760328, -3.049154247));
            BodeList[1].Add(new StruBode(10, 0.006864021, -2.798889677));
            BodeList[1].Add(new StruBode(6.8, 0.006984611,  0.909483914));
            BodeList[1].Add(new StruBode(4.6, 0.007127255,  1.958760035));
            BodeList[1].Add(new StruBode(3.2, 0.007246006,  2.004019792));
            BodeList[1].Add(new StruBode(2.2, 0.007306623,  2.200261139));
            BodeList[1].Add(new StruBode(1.5, 0.007365273,  3.566014519));
            BodeList[1].Add(new StruBode(1, 0.007405007,  4.094259779));
        }

        // -----------------------------------------------------------
        // Get Min / Max of Z, Theta 
        // -----------------------------------------------------------
        #region MIN MAX
        private void GetMinZImpe()
        {
            double mv = 100000;
            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                for (int i = 0; i < BodeList[mloop].Count; i++)
                {
                    if (BodeList[mloop][i].Zimpe < mv)
                    {
                        mv = BodeList[mloop][i].Zimpe;
                    }
                }
            }

            if (mv < 9999) { minZimpe = mv; }
            else { minZimpe = 0; }
            minZimpeY = 0.001;
        }

        private void GetMaxZImpe()
        {
            double mv = 0.0;
            double dblsum = 0.0;
            double tcount = 0.0;

            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                for (int i = 0; i < BodeList[mloop].Count; i++)
                {
                    if (BodeList[mloop][i].Zimpe > mv)
                    {
                        mv = BodeList[mloop][i].Zimpe;
                    }

                    dblsum += (BodeList[mloop][i].Zimpe);
                    tcount = tcount + 1;
                }
            }

            maxZimpe = mv;            
            maxZimpeY = 0.1;
            if (tcount > 0.0) { avgZimpe = dblsum / tcount; }
            else { avgZimpe = 0.0; }
        }

        private void GetMinTheta()
        {
            double mv = 100000;
            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                for (int i = 0; i < BodeList[mloop].Count; i++)
                {
                    if (BodeList[mloop][i].Theta < mv)
                    {
                        mv = BodeList[mloop][i].Theta;
                    }
                }
            }

            OneTickY = 25;
            CoordSub = 12.5; // coordsub = onetickY / 2;
            if (mv != 10000)
            {
                minTheta = mv;
                minThetaY = (((int)(Math.Abs(mv) / (double)OneTickY)) + 1) * OneTickY;
                // minThetaY = (((int) (Math.Abs(mv) / 25.0)) + 1) * 25.0;
                if (mv < 0)
                {
                    minThetaY *= (-1.0);
                }

                if (minThetaY > 0) minThetaY = -25;
            }
            else
            {
                minTheta = 0;
            }
        }

        private void GetMaxTheta()
        {
            double mv = 0.0;
            double dblsum = 0.0;
            double tcount = 0;

            for (int mloop = 0; mloop < MAX_Graph; mloop++)
            {
                for (int i = 0; i < BodeList[mloop].Count; i++)
                {
                    if (BodeList[mloop][i].Theta > mv)
                    {
                        mv = BodeList[mloop][i].Theta;
                    }

                    dblsum += (BodeList[mloop][i].Theta);
                    tcount = tcount + 1;
                }
            }

            OneTickY = 25;
            maxTheta = mv;
            // maxThetaY = ((int)(mv / 25.0) + 1) * 25.0;
            maxThetaY = ((int)(mv / OneTickY) + 1) * OneTickY;

            if (tcount > 0.0) { avgTheta = dblsum / tcount; }
            else { avgTheta = 0.0; }
        }
        #endregion
        // -----------------------------------------------------------


        // -----------------------------------------------------------
        // pse start

        //public void AddListAll(List<BindingList<DisplayZItem>> fileDataList)
        //{
        //    foreach(BindingList<DisplayZItem> displayZItemsList in fileDataList)
        //    {
        //        foreach(DisplayZItem displayZItem in displayZItemsList)
        //        {
        //            if (!Double.IsNaN(displayZItem.Zmod) && !Double.IsNaN(displayZItem.Zphase))
        //                BodeList[fileDataList.IndexOf(displayZItemsList)].Add(new StruBode(displayZItem.Freq, displayZItem.Zmod, displayZItem.Zphase));
        //        }
        //    }
        //    this.Invalidate();
        //}
        // pse end
        //------------------------------------------------------------
        // public async void AddList(double freq, double Z, double theta)
        public void AddList(double freq, double Z, double theta)
        {
            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > 49) mtActiveGraphIndex = 0;
            BodeList[mtActiveGraphIndex].Add(new StruBode(freq, Z, theta));
            //await Task.Run(() => this.Invalidate());
        }

        //public void RemoveList(int ridx)
        //{
        //    BodeList.RemoveAt(ridx);
        //    this.Invalidate();
        //}
        // ----------------------------------------------------------



        private float GetXCoord(float x, double xtick, double expval)
        {
            double logval = 0.0;
            if (expval <= 0.001)
            {
                return ((float)0);
            }

            try
            {
                logval = 1 + Math.Log10(expval);
                logval = logval * 10;
                logval = logval * xtick;
                return ((float) (x + logval));
            }
            catch
            {
                return (x);
            }


        }

        // BODETYPE.Z_Impedance:
        private float GetYCoord(float y, double ytick, double expval, double ep_add)
        {
            double logval = 0.0;
            try
            {
                logval = Math.Log10(expval);
                //logval = 3 + logval;

                logval = logval + ep_add;

                logval = logval * 10;
                logval = logval * ytick;
                return ((float)(y - logval));
            }
            catch
            {
                return (y);
            }
        }
        
        // BODETYPE.Theta
        private float GetYCoord(float y, double ytick, int ycount, double expval)
        {
            double logval = 0.0, yoffset;
            try
            {
                // yoffset = Math.Abs(minThetaY / 12.5) ; 
                yoffset = Math.Abs(minThetaY / CoordSub);
                if (maxThetaY == minThetaY)
                    return (y);
                logval = yoffset + (expval / (maxThetaY - minThetaY)) * ycount;
                logval = logval * ytick ;
                return ((float) (y + logval));
            }
            catch
            {
                return (y);
            }
        }

        // --------------------------------------------
        // Text Display
        // --------------------------------------------
        private static void DisplayText(Graphics eg, string txtmsg, float fontsize, PointF xPos, float xAngle, Color brColor)
        {
            Font sizedFont = new Font("Noto Sans KR Regular", fontsize);
            SolidBrush coloredBrush = new SolidBrush(brColor);

            SizeF txt = new SizeF(0, 0);
            try
            {
                txt = eg.MeasureString(txtmsg, sizedFont);
            }
            catch { }
            finally { }

            try
            {
                PointF newpos = new PointF(xPos.X, xPos.Y);
                StringFormat format = new StringFormat();
                format.Alignment = StringAlignment.Center;

                if (xAngle >= 270) xAngle -= 360;
                else if (xAngle >= 180) xAngle = 270 - xAngle;
                else if (xAngle > 90) xAngle = 90 - xAngle;

                using (Matrix matrix = new Matrix())
                {
                    matrix.RotateAt(xAngle, xPos);
                    eg.MultiplyTransform(matrix);

                    eg.DrawString(txtmsg, sizedFont, coloredBrush, new RectangleF(newpos.X, newpos.Y, txt.Width, txt.Width), format);
                    eg.MultiplyTransform(matrix);
                    eg.ResetTransform();
                }
            }
            catch
            {
            }
            finally
            {
            }

        }

        private void mtBodeGraph_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;

            // ------------------------------------------------------
            // Smooth Line
            // ------------------------------------------------------
            g.InterpolationMode = InterpolationMode.HighQualityBilinear;
            g.CompositingQuality = CompositingQuality.HighQuality;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            int wmargin = 30;
            int hmargin = 30;
             
            float x = wmargin + 30;
            float y = hmargin;
            float w = this.Width - ( x + wmargin);
            float h = this.Height - (hmargin * 2) - 30;

            //double xtick = w / 40;
            double xtick = w / 50;
            double ytick = h / 20;

            float[] xtick_coord = new float[50];
            float[] ytick_coord = new float[20];
            
            
            if (mtActiveGraphIndex < 0 || mtActiveGraphIndex > MAX_Graph) mtActiveGraphIndex = 0;
            GraphLineColor[mtActiveGraphIndex] = Color.Blue;

            exp_add = 3;
            if (BodeList[mtActiveGraphIndex].Count > 0)
            {
                // --------------------------------------------
                // 평균값을 구하기 위해 if문 밖으로 꺼내서
                // auto scale 여부와 관계없이 최대/최소를 구한다.
                // --------------------------------------------
                GetMinZImpe();
                GetMaxZImpe();
                GetMinTheta();
                GetMaxTheta();

                // b2b
                if (maxZimpe > 10000)
                {
                    DepthZimpe = 3;
                    maxZimpeY = 100000;
                    minZimpeY = 1000;
                    exp_add = -3;
                }
                else if (maxZimpe > 1000)
                {
                    DepthZimpe = 2;
                    maxZimpeY = 10000;
                    minZimpeY = 100;
                    exp_add = -2;
                }
                else if (maxZimpe > 100)
                {
                    DepthZimpe = 1;
                    maxZimpeY = 1000;
                    minZimpeY = 10;
                    exp_add = -1;
                }
                else if (maxZimpe > 10)
                {
                    DepthZimpe = 0;
                    maxZimpeY = 100;
                    minZimpeY = 1;
                    exp_add = 0;
                }
                else if (maxZimpe > 1)
                {
                    DepthZimpe = -1;
                    maxZimpeY = 10;
                    minZimpeY = 0.1;
                    exp_add = 1;
                }
                else if (maxZimpe > 0.1)
                {
                    DepthZimpe = -2;
                    maxZimpeY = 0.0;
                    minZimpeY = 0.01;
                    exp_add = 2;
                }
                else
                {
                    DepthZimpe = -3;
                    maxZimpeY = 0.1;
                    minZimpeY = 0.001;
                    exp_add = 3;
                }

                mzyDisp = 0.001;

                if (m_enableAutoScaling)
                {
                    // ---------------------
                    // Auto
                    // ---------------------
                    /*
                    minTheta = -2.0;      // min value
                    maxTheta = 34.0;      // max value
                    minThetaY = -25.0;     // min value for coords
                    maxThetaY = 50.0;     // max value for coords

                    
                    */
                    // -------------
                    // Z Impedance
                    // -------------
                    double tavg = 0.000001;
                    DepthZimpe = -7;
                    for (int i = 0; i < 10; i++)
                    {
                        if (avgZimpe < tavg) { break; }
                        tavg *= 10.0;
                        DepthZimpe++;
                    }
                    minZimpeY = tavg / 10.0;
                    maxZimpeY = tavg * 10.0;


                    mzyDisp = minZimpeY;

                    // ----------------------
                    // Theta
                    // 6 : Y-axis tick count
                    // ----------------------
                    //tavg = 5.0 * 6.0;
                    double vgap = maxTheta - minTheta + 1.0;
                    double dtick = 5.0;
                    for (int i = 0; i < 20; i++)
                    {
                        tavg = (i + 1) * 5.0 * 4.0;
                        if (vgap < tavg)
                        {
                            double y__max = ((int)(maxTheta / dtick) + 1) * dtick;
                            double y__min = y__max - (dtick * 3);
                            if (y__min < minTheta)
                            {
                                break;
                            }
                        }
                        dtick += 5.0;
                    }
                    //dtick += 5.0;

                    maxThetaY = ((int)(maxTheta / dtick) + 1) * dtick;
                    minThetaY = maxThetaY - (dtick * 3);

                    OneTickY = (int)dtick; // 25.0;
                    CoordSub = dtick / 2.0; // 12.5;
                }
            }
            else
            {
                // default values
                minZimpe = 0.004;
                maxZimpe = 0.007;
                minZimpeY = 0.001;
                maxZimpeY = 0.1;
                DepthZimpe = -3;

                mzyDisp = 0.001;

                minTheta = -2.0;      // min value
                maxTheta = 34.0;      // max value
                minThetaY = -25.0;     // min value for coords
                maxThetaY = 50.0;     // max value for coords

                avgZimpe = 0.0;
                avgTheta = 0.0;

                OneTickY = 25;
                CoordSub = 12.5;
            }

            #region X_Coord
            for (int i = 0; i < xtick_coord.Length; i++)
            {
                xtick_coord[i] = 0;
            }

            // --------------------------------
            // X-axis
            // --------------------------------
            int aridx = 0;
            double xbase = 0;
            double xtval = 0.1;
            for (int i = 0; i < 10; i++)
            {
                xbase += xtval;
                //if (xbase > maxfreq) break;
                xtick_coord[aridx] = GetXCoord(x, xtick, xbase);
                aridx++;
            }

            xbase = 0.0;
            xtval = 1;
            for (int i = 0; i < 10; i++)
            {                    
                xbase += xtval;
                //if (xbase > maxfreq) break;
                xtick_coord[aridx] = GetXCoord(x, xtick, xbase);
                aridx++;
            }

            xbase = 0.0;
            xtval = 10.0;
            for (int i = 0; i < 10; i++)
            {
                xbase += xtval;
                //if (xbase > maxfreq) break;
                xtick_coord[aridx] = GetXCoord(x, xtick, xbase);
                aridx++;
            }

            xbase = 0.0;
            xtval = 100.0;
            for (int i = 0; i < 10; i++)
            {
                xbase += xtval;
                //if (xbase > maxfreq) break;
                xtick_coord[aridx] = GetXCoord(x, xtick, xbase);
                aridx++;
            }

            xbase = 0.0;
            xtval = 1000.0;
            for (int i = 0; i < 10; i++)
            {
                xbase += xtval;
                //if (xbase > maxfreq) break;
                xtick_coord[aridx] = GetXCoord(x, xtick, xbase);
                aridx++;
            }

            #endregion


            #region Y_Coord

            for (int i = 0; i < ytick_coord.Length; i++)
            {
                ytick_coord[i] = 0;
            }

            // --------------------------------
            // Y-axis
            // --------------------------------
            int aridy = 0;
            int m_ycoord = 1;
            
            if (pBoDEtype == BODETYPE.Z_Impedance)
            {
                // pBoDEtype == BODETYPE.Z_Impedance
                xbase = 0;
                xtval = mzyDisp; //  minZimpeY;  // 0.001;
                for (int i = 0; i < 10; i++)
                {
                    xbase += xtval;
                    if (xbase > maxfreq) break;
                    ytick_coord[aridy] = GetYCoord(y + h, ytick, xbase, 3);
                    aridy++;
                }

                xbase = 0;
                xtval *= 10; // xtval = 0.01;
                for (int i = 0; i < 10; i++)
                {
                    xbase += xtval;
                    if (xbase > maxfreq) break;
                    ytick_coord[aridy] = GetYCoord(y + h, ytick, xbase, 3);
                    aridy++;
                }
            }
            else
            {
                m_ycoord = (int)((maxThetaY - minThetaY) / CoordSub);
                Array.Resize(ref ytick_coord, m_ycoord);
                if (m_ycoord != 0) ytick = h / m_ycoord;
                else ytick = h / 20;

                for (int i = 0; i < ytick_coord.Length; i++)
                {
                    ytick_coord[i] = 0;
                }

                aridy = 0;
                xbase = minThetaY;
                xtval = CoordSub; // 12.5;
                for (int i = 0; i < ytick_coord.Length; i++)
                {
                    xbase += xtval;
                    ytick_coord[aridy] = GetYCoord(y, ytick, m_ycoord, xbase);
                    aridy++;
                }
            }
            #endregion

            using (Pen ctpen = new Pen(new SolidBrush(Color.Black), 1))
            {
                Pen lipen = new Pen(new SolidBrush(Color.LightGray), 1);

                // --------------------------------------------------
                // Draw Graph outline & Fill
                // --------------------------------------------------
                Brush fillbr = new SolidBrush(pBackcolor);
                g.FillRectangle(fillbr, x, y, w, h);
                g.DrawRectangle(ctpen, x, y, w, h);

                // --------------------------------
                // Tick Labels
                // --------------------------------
                Font Titlefont = new Font("Noto Sans KR Regular", 10);
                Font txtfont = new Font("Noto Sans KR Regular", 8);
                Font expfont = new Font("Noto Sans KR Regular", 6);
                SolidBrush coloredBrush = new SolidBrush(Color.Black);

                // X-AXIS
                g.DrawString("Frequency (Hz)", Titlefont, coloredBrush, x + (w / 2) - 54, y + h + 22);
                try
                {
                    g.DrawString("10", txtfont, coloredBrush, x - 10, y + h + 2);
                    g.DrawString("-1", expfont, coloredBrush, x - 10 + 16, y + h);

                    g.DrawString("10", txtfont, coloredBrush, xtick_coord[9] - 10, y + h + 2);
                    g.DrawString("0", expfont, coloredBrush, xtick_coord[9] - 10 + 16, y + h);

                    g.DrawString("10", txtfont, coloredBrush, xtick_coord[19] - 10, y + h + 2);
                    g.DrawString("1", expfont, coloredBrush, xtick_coord[19] - 10 + 16, y + h);

                    g.DrawString("10", txtfont, coloredBrush, xtick_coord[29] - 10, y + h + 2);
                    g.DrawString("2", expfont, coloredBrush, xtick_coord[29] - 10 + 16, y + h);

                    g.DrawString("10", txtfont, coloredBrush, xtick_coord[39] - 10, y + h + 2);
                    g.DrawString("3", expfont, coloredBrush, xtick_coord[39] - 10 + 16, y + h);

                    g.DrawString("10", txtfont, coloredBrush, xtick_coord[49] - 10, y + h + 2);
                    g.DrawString("4", expfont, coloredBrush, xtick_coord[49] - 10 + 16, y + h);
                }
                catch { }

                // Y-AXIS
                switch (pBoDEtype)
                {
                    case BODETYPE.Z_Impedance:
                        DisplayText(g, "|Z|", 12, new PointF(x-56, y + (h/2) + 15), 270, Color.Black);

                        try
                        { 
                            
                            g.DrawString("10", txtfont, coloredBrush, x - 30, ytick_coord[0] - 10);
                            g.DrawString(DepthZimpe.ToString("d"), expfont, coloredBrush, x - 14, ytick_coord[0] - 14);
                            DepthZimpe++;
                            //g.DrawString("-3", expfont, coloredBrush, x - 14, ytick_coord[0] - 14);

                            g.DrawString("10", txtfont, coloredBrush, x - 30, ytick_coord[9] - 10);
                            g.DrawString(DepthZimpe.ToString("d"), expfont, coloredBrush, x - 14, ytick_coord[9] - 14);
                            DepthZimpe++;
                            //g.DrawString("-2", expfont, coloredBrush, x - 14, ytick_coord[9] - 14);

                            g.DrawString("10", txtfont, coloredBrush, x - 30, ytick_coord[19] - 10);
                            g.DrawString(DepthZimpe.ToString("d"), expfont, coloredBrush, x - 14, ytick_coord[19] - 14);
                            DepthZimpe++;
                            //g.DrawString("-1", expfont, coloredBrush, x - 14, ytick_coord[19] - 14);
                        }
                        catch { }
                        break;

                    case BODETYPE.Theta:
                        DisplayText(g, "theta", 12, new PointF(x - 56, y + (h / 2) + 26), 270, Color.Black);

                        int m_yaxis = (int) minThetaY;
                        string yaxstr = "";
                        try
                        {
                            yaxstr = m_yaxis.ToString("D2");
                            if (yaxstr == "00") yaxstr = " 0";
                            g.DrawString(yaxstr, txtfont, coloredBrush, x - 25, y - 10);
                            m_yaxis += OneTickY; // 25;

                            yaxstr = m_yaxis.ToString("D2");
                            if (yaxstr == "00") yaxstr = "  0";
                            g.DrawString(yaxstr, txtfont, coloredBrush, x - 25, ytick_coord[1] - 10);
                            m_yaxis += OneTickY; // 25;

                            yaxstr = m_yaxis.ToString("D2");
                            if (yaxstr == "00") yaxstr = " 0";
                            g.DrawString(yaxstr, txtfont, coloredBrush, x - 25, ytick_coord[3] - 10);
                            m_yaxis += OneTickY; // 25;

                            yaxstr = m_yaxis.ToString("D2");
                            if (yaxstr == "00") yaxstr = " 0";
                            g.DrawString(yaxstr, txtfont, coloredBrush, x - 25, ytick_coord[5] - 10);
                        }
                        catch { }
                        break;
                }


                // --------------------------------
                // X-axis
                // --------------------------------
                #region X-axis
                try
                {
                    for (int i = 0; i < 50; i++)
                    {
                        if (i % 10 == 0)
                        {
                            if (i > 0)
                            {
                                //g.DrawLine(lipen, xtick_coord[i], y, xtick_coord[i], y + h);
                            }
                            g.DrawLine(ctpen, xtick_coord[i], y + h - 10, xtick_coord[i], y + h);
                        }
                        else
                        {
                            g.DrawLine(ctpen, xtick_coord[i], y + h - 5, xtick_coord[i], y + h);
                        }
                    }
                }
                catch { }
                #endregion

                // --------------------------------
                // Y-axis
                // --------------------------------
                #region Y-axis
                switch (pBoDEtype)
                {
                    case BODETYPE.Z_Impedance:
                        try
                        {
                            for (int i = 0; i < 20; i++)
                            {
                                if (i % 10 == 0)
                                {
                                    if (i > 0)
                                    {
                                        //g.DrawLine(lipen, x, ytick_coord[i], x + w, ytick_coord[i]);
                                    }
                                    g.DrawLine(ctpen, x, ytick_coord[i], x + 10, ytick_coord[i]);
                                }
                                else
                                {
                                    g.DrawLine(ctpen, x, ytick_coord[i], x + 5, ytick_coord[i]);
                                }
                            }
                        }
                        catch { }
                        break;

                    case BODETYPE.Theta:
                        double fndzero = 0;
                        try
                        {
                            for (int i = 0; i < ytick_coord.Length; i++)
                            {
                                fndzero = minThetaY + ((double)(i + 1) * 12.5);
                                if (fndzero == 0.0)
                                {
                                    g.DrawLine(ctpen, x, ytick_coord[i], x + w, ytick_coord[i]);
                                }
                                if (fndzero == -25.0 || fndzero == -75.0 ||
                                     fndzero == 25.0 || fndzero == 75.0 || fndzero == 125.0 || fndzero == 175.0)
                                {
                                    g.DrawLine(ctpen, x, ytick_coord[i], x + 10, ytick_coord[i]);
                                }
                                else
                                {
                                    g.DrawLine(ctpen, x, ytick_coord[i], x + 5, ytick_coord[i]);
                                }
                            }
                        }
                        catch { }
                        break;
                }
                #endregion

                // --------------------------------
                // Graph
                // --------------------------------
                using (Brush fillcr = new SolidBrush(Color.IndianRed))  // SolidBrush(Color.Black);
                {
                    PointF xypoint = new Point();
                    
                    for (int mloop = 0; mloop < MAX_Graph; mloop++)
                    {
                        Pen linePen = new Pen(GraphLineColor[mloop]);
                        Brush inactBr = new SolidBrush(Color.Gray);
                        Brush actBr = new SolidBrush(Color.Blue);
                        if (mloop == mtActiveGraphIndex)
                        {
                            linePen.DashStyle = DashStyle.Solid;
                            linePen.Width = 2.0f;
                        }
                        else
                        {
                            linePen.DashStyle = DashStyle.Solid;
                        }

                        sPathXY[mloop].Reset();
                        sPointXY[mloop].Clear();

                        for (int i = 0; i < BodeList[mloop].Count; i++)
                        {
                            switch (pBoDEtype)
                            {
                                case BODETYPE.Z_Impedance:
                                    try
                                    {
                                        xypoint.X = GetXCoord(x, xtick, BodeList[mloop][i].freq);
                                        if (xypoint.X <= x) xypoint.X = x + 1;
                                        if (xypoint.X > (x + w)) xypoint.X = (x + w) - 2;
                                        else if (xypoint.X == (x + w)) xypoint.X = (x + w) - 1;

                                        xypoint.Y = GetYCoord(y + h, ytick, BodeList[mloop][i].Zimpe, exp_add);
                                        if (xypoint.Y <= y) xypoint.Y = y + 1;
                                        if (xypoint.Y > (y + h)) xypoint.Y = (y + h) - 2;
                                        else if (xypoint.Y == (y + h)) xypoint.Y = (y + h) - 1;

                                        if (mloop == mtActiveGraphIndex && mtActivePointIndex == i)
                                        {
                                            g.FillRectangle(fillcr, xypoint.X - 3.5f, xypoint.Y - 3.5f, 7, 7);
                                        }
                                        else if (mloop == mtActiveGraphIndex && mtActivePointIndex != i)
                                        {
                                            g.FillRectangle(actBr, xypoint.X - 2.5f, xypoint.Y - 2.5f, 5, 5);
                                        }
                                        else
                                        {
                                            g.FillRectangle(inactBr, xypoint.X - 1.5f, xypoint.Y - 1.5f, 3, 3);
                                        }
                                    }
                                    catch { }
                                    break;

                                case BODETYPE.Theta:
                                    try
                                    {
                                        xypoint.X = GetXCoord(x, xtick, BodeList[mloop][i].freq);

                                        if (xypoint.X <= x) xypoint.X = x + 1;
                                        if (xypoint.X > (x + w)) xypoint.X = (x + w) - 2;
                                        else if (xypoint.X == (x + w)) xypoint.X = (x + w) - 1;

                                        xypoint.Y = GetYCoord(y, ytick, m_ycoord, BodeList[mloop][i].Theta);
                                        if (xypoint.Y <= y) xypoint.Y = y + 1;
                                        if (xypoint.Y > (y + h)) xypoint.Y = (y + h) - 2;
                                        else if (xypoint.Y == (y + h)) xypoint.Y = (y + h) - 1;

                                        if (mloop == mtActiveGraphIndex && mtActivePointIndex == i)
                                        {
                                            g.FillRectangle(fillcr, xypoint.X - 3.5f, xypoint.Y - 3.5f, 7, 7);
                                        }
                                        else if (mloop == mtActiveGraphIndex && mtActivePointIndex != i)
                                        {
                                            g.FillRectangle(actBr, xypoint.X - 2.5f, xypoint.Y - 2.5f, 5, 5);
                                        }
                                        else
                                        {
                                            g.FillRectangle(inactBr, xypoint.X - 1.5f, xypoint.Y - 1.5f, 3, 3);
                                        }
                                    }
                                    catch { }
                                    break;
                            }

                            try
                            {
                                sPointXY[mloop].Add(xypoint);
                                if (i > 0)
                                {
                                    g.DrawLine(linePen, sPointXY[mloop][i - 1], sPointXY[mloop][i]);  //pse g.DrawLine(ctPen, sPointXY[mloop][i - 1], sPointXY[mloop][i]);
                                    sPathXY[mloop].AddLine(sPointXY[mloop][i - 1], sPointXY[mloop][i]);
                                }
                            }
                            catch { }
                        }
                    }
                }
                lipen.Dispose();
            }

        }

        private void mtBodeGraph_Resize(object sender, EventArgs e)
        {
            //if (this.Width < 100 || this.Height < 80) return;
            //this.Refresh();
            this.Invalidate();
        }
    }
}
#endregion