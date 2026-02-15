namespace MathMethodsApp
{
    partial class MainForm
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.ToolStripMenuItem labMenu;
        private System.Windows.Forms.ToolStripMenuItem calculateMenu;
        private System.Windows.Forms.ToolStripMenuItem clearMenu;
        private System.Windows.Forms.TextBox textBoxA;
        private System.Windows.Forms.TextBox textBoxB;
        private System.Windows.Forms.TextBox textBoxE;
        private System.Windows.Forms.TextBox textBoxFunc;
        private System.Windows.Forms.Label labelA;
        private System.Windows.Forms.Label labelB;
        private System.Windows.Forms.Label labelE;
        private System.Windows.Forms.Label labelFunc;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.labMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.calculateMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.clearMenu = new System.Windows.Forms.ToolStripMenuItem();
            this.textBoxA = new System.Windows.Forms.TextBox();
            this.textBoxB = new System.Windows.Forms.TextBox();
            this.textBoxE = new System.Windows.Forms.TextBox();
            this.textBoxFunc = new System.Windows.Forms.TextBox();
            this.labelA = new System.Windows.Forms.Label();
            this.labelB = new System.Windows.Forms.Label();
            this.labelE = new System.Windows.Forms.Label();
            this.labelFunc = new System.Windows.Forms.Label();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.menuStrip.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.labMenu});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(1047, 24);
            this.menuStrip.TabIndex = 0;
            // 
            // labMenu
            // 
            this.labMenu.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.calculateMenu,
            this.clearMenu});
            this.labMenu.Name = "labMenu";
            this.labMenu.Size = new System.Drawing.Size(55, 20);
            this.labMenu.Text = "Лаба 1";
            // 
            // calculateMenu
            // 
            this.calculateMenu.Name = "calculateMenu";
            this.calculateMenu.Size = new System.Drawing.Size(135, 22);
            this.calculateMenu.Text = "Рассчитать";
            this.calculateMenu.Click += new System.EventHandler(this.calculateMenu_Click);
            // 
            // clearMenu
            // 
            this.clearMenu.Name = "clearMenu";
            this.clearMenu.Size = new System.Drawing.Size(135, 22);
            this.clearMenu.Text = "Очистить";
            this.clearMenu.Click += new System.EventHandler(this.clearMenu_Click);
            // 
            // textBoxA
            // 
            this.textBoxA.Location = new System.Drawing.Point(38, 37);
            this.textBoxA.Name = "textBoxA";
            this.textBoxA.Size = new System.Drawing.Size(72, 20);
            this.textBoxA.TabIndex = 2;
            // 
            // textBoxB
            // 
            this.textBoxB.Location = new System.Drawing.Point(38, 67);
            this.textBoxB.Name = "textBoxB";
            this.textBoxB.Size = new System.Drawing.Size(72, 20);
            this.textBoxB.TabIndex = 4;
            // 
            // textBoxE
            // 
            this.textBoxE.Location = new System.Drawing.Point(38, 100);
            this.textBoxE.Name = "textBoxE";
            this.textBoxE.Size = new System.Drawing.Size(72, 20);
            this.textBoxE.TabIndex = 6;
            // 
            // textBoxFunc
            // 
            this.textBoxFunc.Location = new System.Drawing.Point(38, 127);
            this.textBoxFunc.Name = "textBoxFunc";
            this.textBoxFunc.Size = new System.Drawing.Size(184, 20);
            this.textBoxFunc.TabIndex = 8;
            // 
            // labelA
            // 
            this.labelA.Location = new System.Drawing.Point(10, 40);
            this.labelA.Name = "labelA";
            this.labelA.Size = new System.Drawing.Size(22, 23);
            this.labelA.TabIndex = 1;
            this.labelA.Text = "a";
            // 
            // labelB
            // 
            this.labelB.Location = new System.Drawing.Point(10, 70);
            this.labelB.Name = "labelB";
            this.labelB.Size = new System.Drawing.Size(22, 23);
            this.labelB.TabIndex = 3;
            this.labelB.Text = "b";
            // 
            // labelE
            // 
            this.labelE.Location = new System.Drawing.Point(10, 100);
            this.labelE.Name = "labelE";
            this.labelE.Size = new System.Drawing.Size(22, 23);
            this.labelE.TabIndex = 5;
            this.labelE.Text = "e";
            // 
            // labelFunc
            // 
            this.labelFunc.Location = new System.Drawing.Point(10, 130);
            this.labelFunc.Name = "labelFunc";
            this.labelFunc.Size = new System.Drawing.Size(22, 23);
            this.labelFunc.TabIndex = 7;
            this.labelFunc.Text = "f(x)";
            // 
            // chart
            // 
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            this.chart.Location = new System.Drawing.Point(320, 27);
            this.chart.Name = "chart";
            this.chart.Size = new System.Drawing.Size(715, 410);
            this.chart.TabIndex = 9;
            // 
            // MainForm
            // 
            this.ClientSize = new System.Drawing.Size(1047, 511);
            this.Controls.Add(this.labelA);
            this.Controls.Add(this.textBoxA);
            this.Controls.Add(this.labelB);
            this.Controls.Add(this.textBoxB);
            this.Controls.Add(this.labelE);
            this.Controls.Add(this.textBoxE);
            this.Controls.Add(this.labelFunc);
            this.Controls.Add(this.textBoxFunc);
            this.Controls.Add(this.chart);
            this.Controls.Add(this.menuStrip);
            this.MainMenuStrip = this.menuStrip;
            this.Name = "MainForm";
            this.Text = "Метод дихотомии";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
    }
}
