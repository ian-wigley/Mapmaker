// using System;
// using System.Collections.Generic;
// using System.Drawing;
// using System.Drawing.Drawing2D;
// using System.Globalization;
// using System.IO;
// using System.Linq;
// using System.Windows.Forms;
//
// namespace mapmaker
// {
//     // Read-only viewer for the JSON screen files. UI created in code.
//     public class JsonViewerForm : Form
//     {
//         private const int ScreenWidth = 800;
//         private const int ScreenHeight = 600;
//
//         private readonly Panel m_scrollHost = new Panel();
//         private readonly DoubleBufferedPanel m_canvas = new DoubleBufferedPanel();
//         private readonly ComboBox m_screenCombo = new ComboBox();
//         private readonly ComboBox m_zoomCombo = new ComboBox();
//         private readonly CheckBox m_outlines = new CheckBox();
//         private readonly CheckBox m_labels = new CheckBox();
//         private readonly ToolStripStatusLabel m_status = new ToolStripStatusLabel();
//
//         private List<JsonScreen> m_screens = new List<JsonScreen>();
//         private Bitmap m_sheet;
//         private float m_zoom = 1f;
//
//         public JsonViewerForm(string jsonFile)
//         {
//             Text = @"Map Maker - JSON viewer";
//             ClientSize = new Size(1000, 720);
//             StartPosition = FormStartPosition.CenterParent;
//
//             BuildUi();
//
//             if (!string.IsNullOrEmpty(jsonFile))
//             {
//                 LoadJson(jsonFile);
//             }
//         }
//
//         public sealed override string Text
//         {
//             get => base.Text;
//             set => base.Text = value;
//         }
//
//         private void BuildUi()
//         {
//             var bar = new FlowLayoutPanel
//             {
//                 Dock = DockStyle.Top,
//                 Height = 36,
//                 Padding = new Padding(4, 4, 4, 0)
//             };
//
//             var open = new Button { Text = @"Open JSON...", AutoSize = true };
//             open.Click += delegate { OpenJson(); };
//
//             var sheet = new Button { Text = @"Sprite sheet...", AutoSize = true };
//             sheet.Click += delegate { OpenSpriteSheet(); };
//
//             var prev = new Button { Text = @"<", Width = 30 };
//             prev.Click += delegate { Step(-1); };
//
//             var next = new Button { Text = @">", Width = 30 };
//             next.Click += delegate { Step(1); };
//
//             m_screenCombo.DropDownStyle = ComboBoxStyle.DropDownList;
//             m_screenCombo.Width = 200;
//             m_screenCombo.SelectedIndexChanged += delegate { m_canvas.Invalidate(); };
//
//             m_zoomCombo.DropDownStyle = ComboBoxStyle.DropDownList;
//             m_zoomCombo.Width = 70;
//             m_zoomCombo.Items.AddRange(new object[] { "50%", "100%", "150%", "200%" });
//             m_zoomCombo.SelectedIndex = 1;
//             m_zoomCombo.SelectedIndexChanged += delegate { ApplyZoom(); };
//
//             m_outlines.Text = @"Outlines";
//             m_outlines.AutoSize = true;
//             m_outlines.Checked = true;
//             m_outlines.CheckedChanged += delegate { m_canvas.Invalidate(); };
//
//             m_labels.Text = @"Labels";
//             m_labels.AutoSize = true;
//             m_labels.CheckedChanged += delegate { m_canvas.Invalidate(); };
//
//             bar.Controls.AddRange(new Control[] { open, sheet, prev, m_screenCombo, next, m_zoomCombo, m_outlines, m_labels });
//
//             var strip = new StatusStrip();
//             strip.Items.Add(m_status);
//
//             m_scrollHost.Dock = DockStyle.Fill;
//             m_scrollHost.AutoScroll = true;
//             m_scrollHost.BackColor = Color.FromArgb(30, 30, 30);
//
//             m_canvas.Location = new Point(0, 0);
//             m_canvas.Paint += Canvas_Paint;
//             m_canvas.MouseMove += Canvas_MouseMove;
//             m_scrollHost.Controls.Add(m_canvas);
//
//             Controls.Add(m_scrollHost);
//             Controls.Add(bar);
//             Controls.Add(strip);
//
//             ApplyZoom();
//         }
//
//         private void OpenJson()
//         {
//             using (var dlg = new OpenFileDialog())
//             {
//                 dlg.Filter = @"JSON (*.json)|*.json|All files (*.*)|*.*";
//                 if (dlg.ShowDialog(this) == DialogResult.OK)
//                 {
//                     LoadJson(dlg.FileName);
//                 }
//             }
//         }
//
//         private void LoadJson(string fileName)
//         {
//             // try
//             // {
//             //     m_screens = JsonMapLoader.Load(fileName);
//             // }
//             // catch (Exception ex)
//             // {
//             //     MessageBox.Show(this, @"Unable to read the JSON file: " + ex.Message, @"Map Maker");
//             //     return;
//             // }
//
//             Text = @"Map Maker - " + Path.GetFileName(fileName);
//
//             m_screenCombo.Items.Clear();
//             for (var i = 0; i < m_screens.Count; i++)
//             {
//                 var name = string.IsNullOrEmpty(m_screens[i].Name) ? "Screen " + i : m_screens[i].Name;
//                 m_screenCombo.Items.Add(name);
//             }
//             if (m_screenCombo.Items.Count > 0)
//             {
//                 m_screenCombo.SelectedIndex = 0;
//             }
//
//             const string tiles = "underground_tiles_small.png";
//             if (File.Exists(tiles))
//             {
//                 LoadSheet(tiles);
//             }
//
//             FitCanvasToContent();
//             m_status.Text = m_screens.Count + @" screens loaded" +
//                             (m_sheet == null ? " - no sprite sheet loaded, showing placeholders (use 'Sprite sheet...')" : "");
//             m_canvas.Invalidate();
//         }
//
//         private void OpenSpriteSheet()
//         {
//             using (var dlg = new OpenFileDialog())
//             {
//                 dlg.Filter = @"Images (*.png;*.bmp;*.jpg;*.gif)|*.png;*.bmp;*.jpg;*.gif";
//                 if (dlg.ShowDialog(this) != DialogResult.OK) return;
//                 LoadSheet(dlg.FileName);
//                 m_canvas.Invalidate();
//             }
//         }
//
//         private void LoadSheet(string path)
//         {
//             try
//             {
//                 // Copy into a new Bitmap so the file isn't left locked.
//                 using (var img = Image.FromFile(path))
//                 {
//                     var copy = new Bitmap(img);
//                     m_sheet?.Dispose();
//                     m_sheet = copy;
//                 }
//                 m_status.Text = @"Sprite sheet: " + Path.GetFileName(path) + @" (" + m_sheet.Width + @"x" + m_sheet.Height + @")";
//             }
//             catch (Exception ex)
//             {
//                 MessageBox.Show(this, @"Unable to load the image: " + ex.Message, @"Map Maker");
//             }
//         }
//
//         private JsonScreen Current
//         {
//             get
//             {
//                 var i = m_screenCombo.SelectedIndex;
//                 return (i >= 0 && i < m_screens.Count) ? m_screens[i] : null;
//             }
//         }
//
//         private void Step(int delta)
//         {
//             if (m_screenCombo.Items.Count == 0)
//             {
//                 return;
//             }
//             var n = m_screenCombo.Items.Count;
//             m_screenCombo.SelectedIndex = (m_screenCombo.SelectedIndex + delta + n) % n;
//         }
//
//         private void ApplyZoom()
//         {
//             m_zoom = !(m_zoomCombo.SelectedItem is string text) ? 1f : float.Parse(text.TrimEnd('%'), CultureInfo.InvariantCulture) / 100f;
//             FitCanvasToContent();
//             m_canvas.Invalidate();
//         }
//
//         // Size the canvas to the largest extent used by any screen (never smaller than 800x600).
//         private void FitCanvasToContent()
//         {
//             var w = ScreenWidth;
//             var h = ScreenHeight;
//             foreach (var t in m_screens.SelectMany(s => s.Tiles))
//             {
//                 w = Math.Max(w, t.DX + t.DW);
//                 h = Math.Max(h, t.DY + t.DH);
//             }
//             m_canvas.Size = new Size((int)(w * m_zoom), (int)(h * m_zoom));
//         }
//
//         private void Canvas_Paint(object sender, PaintEventArgs e)
//         {
//             var g = e.Graphics;
//             g.Clear(Color.Black);
//             g.ScaleTransform(m_zoom, m_zoom);
//             g.InterpolationMode = InterpolationMode.NearestNeighbor;
//             g.PixelOffsetMode = PixelOffsetMode.Half;
//
//             using (var border = new Pen(Color.DimGray))
//             {
//                 g.DrawRectangle(border, 0, 0, ScreenWidth - 1, ScreenHeight - 1);
//             }
//
//             var screen = Current;
//             if (screen == null)
//             {
//                 return;
//             }
//
//             using (var outline = new Pen(Color.FromArgb(160, Color.Yellow)))
//             using (var font = new Font("Segoe UI", 7f))
//             {
//                 foreach (var t in screen.Tiles)
//                 {
//                     var dest = new Rectangle(t.DX, t.DY, t.DW, t.DH);
//
//                     if (m_sheet != null)
//                     {
//                         g.DrawImage(m_sheet, dest, t.SX, t.SY, t.SW, t.SH, GraphicsUnit.Pixel);
//                     }
//                     else
//                     {
//                         // No sprite sheet: colour by source position so identical tiles match.
//                         var c = Color.FromArgb(70 + (t.SX * 5) % 150, 70 + (t.SY * 3) % 150, 130);
//                         using (Brush b = new SolidBrush(c))
//                         {
//                             g.FillRectangle(b, dest);
//                         }
//                     }
//
//                     if (m_outlines.Checked)
//                     {
//                         g.DrawRectangle(outline, dest);
//                     }
//
//                     if (!m_labels.Checked) continue;
//                     var label = t.SX + "," + t.SY + (string.IsNullOrEmpty(t.Comment) ? "" : "\n" + t.Comment);
//                     g.DrawString(label, font, Brushes.White, dest.X + 2, dest.Y + 2);
//                 }
//             }
//         }
//
//         private void Canvas_MouseMove(object sender, MouseEventArgs e)
//         {
//             var screen = Current;
//             if (screen == null)
//             {
//                 return;
//             }
//
//             var x = (int)(e.X / m_zoom);
//             var y = (int)(e.Y / m_zoom);
//
//             // Topmost tile is the last one drawn, so search backwards.
//             for (var i = screen.Tiles.Count - 1; i >= 0; i--)
//             {
//                 var t = screen.Tiles[i];
//                 if (x < t.DX || x >= t.DX + t.DW || y < t.DY || y >= t.DY + t.DH) continue;
//                 m_status.Text = @"Tile " + i +
//                                 (string.IsNullOrEmpty(t.Comment) ? "" : " (" + t.Comment + ")") +
//                                 @"  source " + t.SX + @"," + t.SY + @" " + t.SW + @"x" + t.SH +
//                                 @"  dest " + t.DX + @"," + t.DY + @" " + t.DW + @"x" + t.DH;
//                 return;
//             }
//             m_status.Text = @"x " + x + @", y " + y;
//         }
//
//         protected override void OnFormClosed(FormClosedEventArgs e)
//         {
//             m_sheet?.Dispose();
//             base.OnFormClosed(e);
//         }
//
//         private sealed class DoubleBufferedPanel : Panel
//         {
//             public DoubleBufferedPanel()
//             {
//                 DoubleBuffered = true;
//                 ResizeRedraw = true;
//             }
//         }
//     }
// }

