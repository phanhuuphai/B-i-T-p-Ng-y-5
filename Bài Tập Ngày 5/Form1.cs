using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Text;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Bài_Tập_Ngày_5
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void địnhDangkToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void hệThốngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            if (rtbNhap.SelectionFont != null && tscCC.SelectedItem != null)
            {

                Font currentFont = rtbNhap.SelectionFont;


                float newSize = float.Parse(tscCC.SelectedItem.ToString());


                rtbNhap.SelectionFont = new Font(currentFont.FontFamily, newSize, currentFont.Style);
            }
        }


        private void toolStripButton2_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Lưu tập tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }


        private void toolStripButton5_Click(object sender, EventArgs e)
        {
            //Khi chọn, tùy thuộc vào trạng thái của nút để xử lý nội dung của vùng văn bản đang được chọn có được gạch dưới hay không.
            if (rtbNhap.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (rtbNhap.SelectionFont.Underline)
                {
                    newFontStyle = rtbNhap.SelectionFont.Style & ~FontStyle.Underline; // Loại bỏ gạch dưới
                }
                else
                {
                    newFontStyle = rtbNhap.SelectionFont.Style | FontStyle.Underline; // Thêm gạch dưới
                }
                rtbNhap.SelectionFont = new Font(rtbNhap.SelectionFont.FontFamily, rtbNhap.SelectionFont.Size, newFontStyle);
            }
            rtbNhap.Focus();
        }
        

        private void Form1_Load(object sender, EventArgs e)
        {
            tscKC.Text = "Tahoma";
            tscCC.Text = "14";
            foreach (FontFamily font in new InstalledFontCollection().Families)
            {
                tscKC.Items.Add(font.Name);
            }
            List<int> listSize = new List<int> { 8, 9, 10, 11, 12, 14, 16, 18, 20, 22, 24, 26, 28, 36, 48, 72 };
            foreach (var s in listSize)
            {
                tscCC.Items.Add(s);
            }
            rtbNhap.Font = new Font("Tahoma", 14);
            rtbNhap.ForeColor = Color.Black;
            rtbNhap.BackColor = Color.White;
            tscKC.Text = "Tahoma";
            tscCC.Text = "14";
        }

        private void tạoVănBảnMớiToolStripMenuItem_Click(object sender, EventArgs e)
        {
            rtbNhap.Clear();
            rtbNhap.Font = new Font("Tahoma", 14);
            rtbNhap.ForeColor = Color.Black;
            rtbNhap.BackColor = Color.White;
            tscKC.Text = "Tahoma";
            tscCC.Text = "14";

            rtbNhap.Focus();
        }

        private void mởTậpTinToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog();
            ofd.Filter = "Text Files (*.txt)|*.txt|Rich Text Files (*.rtf)|*.rtf|All Files (*.*)|*.*";
            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (ofd.FileName.EndsWith(".rtf"))
                {

                    rtbNhap.LoadFile(ofd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {

                    rtbNhap.Text = System.IO.File.ReadAllText(ofd.FileName, System.Text.Encoding.UTF8);
                }
            }
        }

        private void lưuNộiDungVănBảnToolStripMenuItem_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog();
            sfd.Filter = "Rich Text Files (*.rtf)|*.rtf|Text Files (*.txt)|*.txt|All Files (*.*)|*.*";
            if (sfd.ShowDialog() == DialogResult.OK)
            {
                if (sfd.FileName.EndsWith(".rtf"))
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.RichText);
                }
                else
                {
                    rtbNhap.SaveFile(sfd.FileName, RichTextBoxStreamType.PlainText);
                }
                MessageBox.Show("Lưu tập tin thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void toolStripButton1_Click(object sender, EventArgs e)
        {
            rtbNhap.Clear();
            rtbNhap.Font = new Font("Tahoma", 14);
            rtbNhap.ForeColor = Color.Black;
            rtbNhap.BackColor = Color.White;
            tscKC.Text = "Tahoma";
            tscCC.Text = "14";
            rtbNhap.Focus();
        }

        private void tscKC_Click(object sender, EventArgs e)
        {

        }

        private void toolStripButton3_Click(object sender, EventArgs e)
        {
            //Khi chọn, tùy thuộc vào trạng thái của nút để xử lý nội dung của vùng văn bản đang được chọn có được in đậm hay không.
            if (rtbNhap.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (rtbNhap.SelectionFont.Bold)
                {
                    newFontStyle = rtbNhap.SelectionFont.Style & ~FontStyle.Bold; // Loại bỏ in đậm
                }
                else
                {
                    newFontStyle = rtbNhap.SelectionFont.Style | FontStyle.Bold; // Thêm in đậm
                }
                rtbNhap.SelectionFont = new Font(rtbNhap.SelectionFont.FontFamily, rtbNhap.SelectionFont.Size, newFontStyle);
            }
            rtbNhap.Focus();
        }

        private void toolStripButton4_Click(object sender, EventArgs e)
        {
            //Khi chọn, tùy thuộc vào trạng thái của nút để xử lý nội dung của vùng văn bản đang được chọn có được in nghiêng hay không.
            if (rtbNhap.SelectionFont != null)
            {
                FontStyle newFontStyle;
                if (rtbNhap.SelectionFont.Italic)
                {
                    newFontStyle = rtbNhap.SelectionFont.Style & ~FontStyle.Italic; // Loại bỏ in nghiêng
                }
                else
                {
                    newFontStyle = rtbNhap.SelectionFont.Style | FontStyle.Italic; // Thêm in nghiêng
                }
                rtbNhap.SelectionFont = new Font(rtbNhap.SelectionFont.FontFamily, rtbNhap.SelectionFont.Size, newFontStyle);
            }
            rtbNhap.Focus();
        }

        private void rtbNhap_TextChanged(object sender, EventArgs e)
        {

        }

        private void toolStrip1_ItemClicked(object sender, ToolStripItemClickedEventArgs e)
        {

        }

        private void tscCC_Click(object sender, EventArgs e)
        {

        }
    }
}

