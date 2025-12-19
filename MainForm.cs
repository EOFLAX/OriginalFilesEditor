using System;
using System.ComponentModel;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace OriginalFilesEditor
{
    public partial class MainForm : Form
    {
        private TestData _data;
        private BindingList<ForceRow> _forceBinding;
        private BindingList<ExtensionRow> _extensionBinding;
        private PictureBox _forcePictureBox;
        private PictureBox _extensionPictureBox;

        public MainForm()
        {
            InitializeComponent();

            // Create and configure a PictureBox to display a simple force series plot
            _forcePictureBox = new PictureBox();
            _forcePictureBox.Dock = DockStyle.Fill;
            _forcePictureBox.BackColor = Color.White;
            _forcePictureBox.Paint += ForcePictureBox_Paint;
            _forcePictureBox.SizeMode = PictureBoxSizeMode.Normal;

            // Create extension picturebox
            _extensionPictureBox = new PictureBox();
            _extensionPictureBox.Dock = DockStyle.Fill;
            _extensionPictureBox.BackColor = Color.White;
            _extensionPictureBox.Paint += ExtensionPictureBox_Paint;
            _extensionPictureBox.SizeMode = PictureBoxSizeMode.Normal;

            // Add PictureBoxes to the new chart tabs created in the designer
            try
            {
                if (tabPageForceChart != null)
                {
                    tabPageForceChart.Controls.Add(_forcePictureBox);
                    _forcePictureBox.BringToFront();
                }
                if (tabPageExtensionChart != null)
                {
                    tabPageExtensionChart.Controls.Add(_extensionPictureBox);
                    _extensionPictureBox.BringToFront();
                }
            }
            catch
            {
                // Fail silently if the designer controls aren't available
            }
        }

        private void ExtensionPictureBox_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(_extensionPictureBox.BackColor);
            if (_extensionBinding == null || _extensionBinding.Count == 0)
            {
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var f = new Font(FontFamily.GenericSansSerif, 10))
                using (var br = new SolidBrush(Color.Gray))
                {
                    g.DrawString("No extension data", f, br, _extensionPictureBox.ClientRectangle, sf);
                }
                return;
            }

            // margins
            const int marginLeft = 40;
            const int marginRight = 10;
            const int marginTop = 10;
            const int marginBottom = 30;

            var rc = _extensionPictureBox.ClientRectangle;
            var plotRc = new Rectangle(rc.Left + marginLeft, rc.Top + marginTop, Math.Max(1, rc.Width - marginLeft - marginRight), Math.Max(1, rc.Height - marginTop - marginBottom));

            // determine data bounds
            int count = _extensionBinding.Count;
            double xmin = 0;
            double xmax = Math.Max(1, count - 1);
            double ymin = double.MaxValue;
            double ymax = double.MinValue;
            for (int i = 0; i < count; i++)
            {
                double v = _extensionBinding[i].ExtensionMm;
                if (v < ymin) ymin = v;
                if (v > ymax) ymax = v;
            }
            if (ymin == double.MaxValue || ymax == double.MinValue)
            {
                ymin = 0;
                ymax = 1;
            }
            if (Math.Abs(ymax - ymin) < 1e-6)
            {
                ymax = ymin + 1.0;
                ymin = ymin - 1.0;
            }

            // draw axes
            using (var penAxis = new Pen(Color.Black, 1))
            {
                g.DrawLine(penAxis, plotRc.Left, plotRc.Top, plotRc.Left, plotRc.Bottom);
                g.DrawLine(penAxis, plotRc.Left, plotRc.Bottom, plotRc.Right, plotRc.Bottom);
            }

            // draw grid lines and labels
            using (var penGrid = new Pen(Color.LightGray))
            using (var fnt = new Font(FontFamily.GenericSansSerif, 8))
            using (var brush = new SolidBrush(Color.Black))
            {
                int yTicks = 5;
                for (int t = 0; t <= yTicks; t++)
                {
                    double frac = (double)t / yTicks;
                    int y = plotRc.Top + (int)((1.0 - frac) * plotRc.Height);
                    g.DrawLine(penGrid, plotRc.Left, y, plotRc.Right, y);
                    double val = ymin + (yTicks - t) * (ymax - ymin) / yTicks;
                    var lbl = val.ToString("0.###");
                    g.DrawString(lbl, fnt, brush, new PointF(2, y - 7));
                }

                int xTicks = Math.Min(10, Math.Max(1, count - 1));
                for (int t = 0; t <= xTicks; t++)
                {
                    double frac = (double)t / xTicks;
                    int x = plotRc.Left + (int)(frac * plotRc.Width);
                    g.DrawLine(penGrid, x, plotRc.Top, x, plotRc.Bottom);
                    double val = xmin + frac * (xmax - xmin);
                    var lbl = ((int)Math.Round(val)).ToString();
                    var sz = g.MeasureString(lbl, fnt);
                    g.DrawString(lbl, fnt, brush, x - sz.Width / 2, plotRc.Bottom + 2);
                }
            }

            // draw polyline
            using (var pen = new Pen(Color.Green, 1.5f))
            using (var sbrush = new SolidBrush(Color.FromArgb(180, Color.LightGreen)))
            {
                PointF? prev = null;
                for (int i = 0; i < count; i++)
                {
                    double xv = i;
                    double yv = _extensionBinding[i].ExtensionMm;
                    float xpix = plotRc.Left + (float)((xv - xmin) / (xmax - xmin) * plotRc.Width);
                    float ypix = plotRc.Top + (float)((ymax - yv) / (ymax - ymin) * plotRc.Height);
                    var pt = new PointF(xpix, ypix);
                    if (prev != null)
                    {
                        g.DrawLine(pen, prev.Value, pt);
                    }
                    prev = pt;
                }
            }

            // draw axis titles
            using (var fnt = new Font(FontFamily.GenericSansSerif, 9))
            using (var brush = new SolidBrush(Color.Black))
            {
                var sz = g.MeasureString("Index", fnt);
                g.DrawString("Index", fnt, brush, plotRc.Left + (plotRc.Width - sz.Width) / 2, plotRc.Bottom + 14);

                var matrix = g.Transform;
                g.TranslateTransform(8, plotRc.Top + (plotRc.Height + 0) / 2);
                g.RotateTransform(-90);
                var ytitle = "Extension (mm)";
                var ysz = g.MeasureString(ytitle, fnt);
                g.DrawString(ytitle, fnt, brush, -ysz.Width / 2, -ysz.Height / 2);
                g.Transform = matrix;
            }
        }

        private void ForcePictureBox_Paint(object sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.Clear(_forcePictureBox.BackColor);
            if (_forceBinding == null || _forceBinding.Count == 0)
            {
                // draw placeholder text
                using (var sf = new StringFormat { Alignment = StringAlignment.Center, LineAlignment = StringAlignment.Center })
                using (var f = new Font(FontFamily.GenericSansSerif, 10))
                using (var br = new SolidBrush(Color.Gray))
                {
                    g.DrawString("No force data", f, br, _forcePictureBox.ClientRectangle, sf);
                }
                return;
            }

            // margins
            const int marginLeft = 40;
            const int marginRight = 10;
            const int marginTop = 10;
            const int marginBottom = 30;

            var rc = _forcePictureBox.ClientRectangle;
            var plotRc = new Rectangle(rc.Left + marginLeft, rc.Top + marginTop, Math.Max(1, rc.Width - marginLeft - marginRight), Math.Max(1, rc.Height - marginTop - marginBottom));

            // determine data bounds
            int count = _forceBinding.Count;
            double xmin = 0;
            double xmax = Math.Max(1, count - 1);
            double ymin = double.MaxValue;
            double ymax = double.MinValue;
            for (int i = 0; i < count; i++)
            {
                double v = _forceBinding[i].ForceKn;
                if (v < ymin) ymin = v;
                if (v > ymax) ymax = v;
            }
            if (ymin == double.MaxValue || ymax == double.MinValue)
            {
                ymin = 0;
                ymax = 1;
            }
            // if flat line, expand range
            if (Math.Abs(ymax - ymin) < 1e-6)
            {
                ymax = ymin + 1.0;
                ymin = ymin - 1.0;
            }

            // draw axes
            using (var penAxis = new Pen(Color.Black, 1))
            {
                // Y axis
                g.DrawLine(penAxis, plotRc.Left, plotRc.Top, plotRc.Left, plotRc.Bottom);
                // X axis
                g.DrawLine(penAxis, plotRc.Left, plotRc.Bottom, plotRc.Right, plotRc.Bottom);
            }

            // draw grid lines and labels
            using (var penGrid = new Pen(Color.LightGray))
            using (var fnt = new Font(FontFamily.GenericSansSerif, 8))
            using (var brush = new SolidBrush(Color.Black))
            {
                int yTicks = 5;
                for (int t = 0; t <= yTicks; t++)
                {
                    double frac = (double)t / yTicks;
                    int y = plotRc.Top + (int)((1.0 - frac) * plotRc.Height);
                    g.DrawLine(penGrid, plotRc.Left, y, plotRc.Right, y);
                    double val = ymin + (yTicks - t) * (ymax - ymin) / yTicks;
                    var lbl = val.ToString("0.###");
                    g.DrawString(lbl, fnt, brush, new PointF(2, y - 7));
                }

                int xTicks = Math.Min(10, Math.Max(1, count - 1));
                for (int t = 0; t <= xTicks; t++)
                {
                    double frac = (double)t / xTicks;
                    int x = plotRc.Left + (int)(frac * plotRc.Width);
                    g.DrawLine(penGrid, x, plotRc.Top, x, plotRc.Bottom);
                    double val = xmin + frac * (xmax - xmin);
                    var lbl = ((int)Math.Round(val)).ToString();
                    var sz = g.MeasureString(lbl, fnt);
                    g.DrawString(lbl, fnt, brush, x - sz.Width / 2, plotRc.Bottom + 2);
                }
            }

            // draw polyline
            using (var pen = new Pen(Color.Blue, 1.5f))
            using (var sbrush = new SolidBrush(Color.FromArgb(180, Color.LightBlue)))
            {
                PointF? prev = null;
                for (int i = 0; i < count; i++)
                {
                    double xv = i;
                    double yv = _forceBinding[i].ForceKn;
                    float xpix = plotRc.Left + (float)((xv - xmin) / (xmax - xmin) * plotRc.Width);
                    float ypix = plotRc.Top + (float)((ymax - yv) / (ymax - ymin) * plotRc.Height);
                    var pt = new PointF(xpix, ypix);
                    if (prev != null)
                    {
                        g.DrawLine(pen, prev.Value, pt);
                    }
                    prev = pt;
                }
            }

            // draw axis titles
            using (var fnt = new Font(FontFamily.GenericSansSerif, 9))
            using (var brush = new SolidBrush(Color.Black))
            {
                var sz = g.MeasureString("Index", fnt);
                g.DrawString("Index", fnt, brush, plotRc.Left + (plotRc.Width - sz.Width) / 2, plotRc.Bottom + 14);

                // draw rotated Y title
                var matrix = g.Transform;
                g.TranslateTransform(8, plotRc.Top + (plotRc.Height + 0) / 2);
                g.RotateTransform(-90);
                var ytitle = "Force (kN)";
                var ysz = g.MeasureString(ytitle, fnt);
                g.DrawString(ytitle, fnt, brush, -ysz.Width / 2, -ysz.Height / 2);
                g.Transform = matrix;
            }
        }

        private void btnLoad_Click(object sender, EventArgs e)
        {
            using (var ofd = new OpenFileDialog())
            {
                ofd.Filter = "VAL files (*.val)|*.val|MVL files (*.mvl)|*.mvl|All files (*.*)|*.*";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    LoadFiles(ofd.FileName);
                }
            }
        }

        private void LoadFiles(string path)
        {
            try
            {
                string dir = Path.GetDirectoryName(path);
                string baseName = Path.GetFileNameWithoutExtension(path);
                // Determine .val, .mvl, .cov paths
                string valPath = Path.Combine(dir ?? "", baseName + ".val");
                string mvlPath = Path.Combine(dir ?? "", baseName + ".mvl");
                string covPath = Path.Combine(dir ?? "", baseName + ".cov");
                _data = new TestData();
                if (File.Exists(valPath)) ValParser.Parse(valPath, _data);
                if (File.Exists(valPath)) MvlParser.Parse(mvlPath, _data);
                if (File.Exists(mvlPath)) MvlParser.ParseForceSeries(mvlPath, _data);
                if (File.Exists(covPath)) CovParser.Parse(covPath, _data);
                BindNumeric();
                BindForceSeries();
                BindExtensionSeries();
                lblStatus.Text = $"Loaded {baseName}";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error loading files: " + ex.Message);
            }
        }

        private void BindNumeric()
        {
            if (_data == null)
                return;
            txtPmax.Text = (_data.Pmax / 1000.0f).ToString("0.###");
            txtPQ.Text = (_data.PQ / 1000.0f).ToString("0.###");
            txtKQ.Text = _data.KQ.ToString("0.###");
            txtRatio.Text = _data.Ratio.ToString("0.###");
            txtR.Text = _data.R.ToString("0.###");
            txtCycles.Text = _data.Cycles.ToString();
        }

        private void BindForceSeries()
        {
            _forceBinding = new BindingList<ForceRow>();
            if (_data != null && _data.ForceSeries != null)
            {
                for (int i = 0; i < _data.ForceSeries.Count; i++)
                {
                    // display as kN for readability
                    _forceBinding.Add(new ForceRow { Index = i, ForceKn = _data.ForceSeries[i] / 1000.0f });
                }
            }
            gridForce.DataSource = _forceBinding;

            // Rename headers for readability and mark index column as read-only
            if (gridForce.Columns.Count >= 2)
            {
                gridForce.Columns[0].HeaderText = "Time index";
                gridForce.Columns[0].ReadOnly = true;
                gridForce.Columns[1].HeaderText = "Force (kN)";
            }

            // Refresh picture box plot
            try
            {
                _forcePictureBox?.Invalidate();
            }
            catch
            {
                // ignore
            }
        }

        private void BindExtensionSeries()
        {
            _extensionBinding = new BindingList<ExtensionRow>();
            if (_data != null && _data.ExtensionSeries != null)
            {
                for (int i = 0; i < _data.ExtensionSeries.Count; i++)
                {
                    _extensionBinding.Add(new ExtensionRow { Index = i, ExtensionMm = _data.ExtensionSeries[i] });
                }
            }
            gridExtension.DataSource = _extensionBinding;

            if (gridExtension.Columns.Count >= 2)
            {
                gridExtension.Columns[0].HeaderText = "Index";
                gridExtension.Columns[0].ReadOnly = true;
                gridExtension.Columns[1].HeaderText = "Extension (mm)";
            }

            try
            {
                _extensionPictureBox?.Invalidate();
            }
            catch
            {
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_data == null) return;
            try
            {
                // Update numeric values from text boxes
                float pmaxKn;
                if (float.TryParse(txtPmax.Text, out pmaxKn))
                    _data.Pmax = pmaxKn * 1000f;
                float pqKn;
                if (float.TryParse(txtPQ.Text, out pqKn))
                    _data.PQ = pqKn * 1000f;
                float kqValue;
                if (float.TryParse(txtKQ.Text, out kqValue))
                    _data.KQ = kqValue;
                float ratioValue;
                if (float.TryParse(txtRatio.Text, out ratioValue))
                    _data.Ratio = ratioValue;
                float rValue;
                if (float.TryParse(txtR.Text, out rValue))
                    _data.R = rValue;
                float cyclesValue;
                if (float.TryParse(txtCycles.Text, out cyclesValue))
                    _data.Cycles = cyclesValue;
                // Update force series from grid
                for (int i = 0; i < _forceBinding.Count && i < _data.ForceSeries.Count; i++)
                {
                    _data.ForceSeries[i] = _forceBinding[i].ForceKn * 1000f;
                }
                // Update extension series from grid
                for (int i = 0; i < _extensionBinding.Count && i < _data.ExtensionSeries.Count; i++)
                {
                    _data.ExtensionSeries[i] = _extensionBinding[i].ExtensionMm;
                }
                // Write to files
                ValParser.Write(_data);
                MvlParser.WriteForceSeries(_data);
                MvlParser.Write(_data);
                CovParser.Write(_data);
                lblStatus.Text = "Changes saved.";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error saving changes: " + ex.Message);
            }
        }

        private class ForceRow
        {
            public int Index { get; set; }
            public float ForceKn { get; set; }
        }

        private class ExtensionRow
        {
            public int Index { get; set; }
            public float ExtensionMm { get; set; }
        }
    }
}