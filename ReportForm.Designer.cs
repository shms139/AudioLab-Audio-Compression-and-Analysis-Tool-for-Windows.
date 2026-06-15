namespace AudioLab
{
    partial class ReportForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.mainPanel = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblSubTitle = new System.Windows.Forms.Label();
            this.panelContent = new System.Windows.Forms.Panel();

            // ── قسم حجم الملف ──
            this.panelSize = new System.Windows.Forms.Panel();
            this.lblSizeTitle = new System.Windows.Forms.Label();
            this.lblOriginalSizeKey = new System.Windows.Forms.Label();
            this.lblOriginalSizeVal = new System.Windows.Forms.Label();
            this.lblCompressedSizeKey = new System.Windows.Forms.Label();
            this.lblCompressedSizeVal = new System.Windows.Forms.Label();
            this.lblSavingKey = new System.Windows.Forms.Label();
            this.lblSavingVal = new System.Windows.Forms.Label();

            // ── قسم الوقت ──
            this.panelTime = new System.Windows.Forms.Panel();
            this.lblTimeTitle = new System.Windows.Forms.Label();
            this.lblElapsedKey = new System.Windows.Forms.Label();
            this.lblElapsedVal = new System.Windows.Forms.Label();
            this.lblStartKey = new System.Windows.Forms.Label();
            this.lblStartVal = new System.Windows.Forms.Label();
            this.lblEndKey = new System.Windows.Forms.Label();
            this.lblEndVal = new System.Windows.Forms.Label();

            // ── قسم الخوارزمية ──
            this.panelAlgo = new System.Windows.Forms.Panel();
            this.lblAlgoTitle = new System.Windows.Forms.Label();
            this.lblAlgoNameKey = new System.Windows.Forms.Label();
            this.lblAlgoNameVal = new System.Windows.Forms.Label();
            this.lblSampleRateKey = new System.Windows.Forms.Label();
            this.lblSampleRateVal = new System.Windows.Forms.Label();
            this.lblLevelsKey = new System.Windows.Forms.Label();
            this.lblLevelsVal = new System.Windows.Forms.Label();
            this.lblBitsKey = new System.Windows.Forms.Label();
            this.lblBitsVal = new System.Windows.Forms.Label();
            this.lblDeltaStepKey = new System.Windows.Forms.Label();
            this.lblDeltaStepVal = new System.Windows.Forms.Label();
            this.lblStepUpKey = new System.Windows.Forms.Label();
            this.lblStepUpVal = new System.Windows.Forms.Label();
            this.lblStepDownKey = new System.Windows.Forms.Label();
            this.lblStepDownVal = new System.Windows.Forms.Label();

            // ── شريط التوفير المرئي ──
            this.panelRatio = new System.Windows.Forms.Panel();
            this.lblRatioTitle = new System.Windows.Forms.Label();
            this.lblRatioOriginal = new System.Windows.Forms.Label();
            this.lblRatioSaved = new System.Windows.Forms.Label();
            this.panelBar = new System.Windows.Forms.Panel();
            this.panelBarFill = new System.Windows.Forms.Panel();
            this.lblRatioPercent = new System.Windows.Forms.Label();

            // ── أزرار ──
            this.bottomPanel = new System.Windows.Forms.Panel();
            this.btnClose = new System.Windows.Forms.Button();
            this.btnExport = new System.Windows.Forms.Button();

            this.SuspendLayout();

            // ════════════════════════════════
            // النافذة
            // ════════════════════════════════
            this.Text = "تقرير الضغط";
            this.Size = new System.Drawing.Size(580, 700);
            this.MinimumSize = new System.Drawing.Size(580, 700);
            this.MaximumSize = new System.Drawing.Size(580, 700);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.ForeColor = System.Drawing.Color.White;
            this.Font = new System.Drawing.Font("Segoe UI", 9f);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;

            // ════════════════════════════════
            // mainPanel
            // ════════════════════════════════
            this.mainPanel.Dock = System.Windows.Forms.DockStyle.Fill;
            this.mainPanel.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.mainPanel.Padding = new System.Windows.Forms.Padding(15);

            // العنوان
            this.lblTitle.Text = "📋 تقرير عملية الضغط";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 14f, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.lblTitle.AutoSize = false;
            this.lblTitle.Size = new System.Drawing.Size(540, 35);
            this.lblTitle.Location = new System.Drawing.Point(15, 15);

            this.lblSubTitle.Text = $"تاريخ التقرير: {System.DateTime.Now:yyyy/MM/dd  HH:mm:ss}";
            this.lblSubTitle.ForeColor = System.Drawing.Color.FromArgb(120, 120, 120);
            this.lblSubTitle.AutoSize = false;
            this.lblSubTitle.Size = new System.Drawing.Size(540, 20);
            this.lblSubTitle.Location = new System.Drawing.Point(15, 50);

            // panelContent - يحتوي كل الأقسام
            this.panelContent.Size = new System.Drawing.Size(548, 530);
            this.panelContent.Location = new System.Drawing.Point(15, 75);
            this.panelContent.BackColor = System.Drawing.Color.FromArgb(30, 30, 30);
            this.panelContent.AutoScroll = true;

            // ════════════════════════════════
            // panelSize - حجم الملف
            // ════════════════════════════════
            BuildSectionPanel(this.panelSize, 0);

            this.lblSizeTitle.Text = "📦 حجم الملف";
            BuildSectionTitle(this.lblSizeTitle, this.panelSize);

            BuildRow(this.lblOriginalSizeKey, "الحجم الأصلي:", this.panelSize, 0);
            BuildRow(this.lblOriginalSizeVal, "---", this.panelSize, 0, isValue: true);
            BuildRow(this.lblCompressedSizeKey, "الحجم بعد الضغط:", this.panelSize, 1);
            BuildRow(this.lblCompressedSizeVal, "---", this.panelSize, 1, isValue: true);
            BuildRow(this.lblSavingKey, "نسبة التوفير:", this.panelSize, 2);
            BuildRow(this.lblSavingVal, "---", this.panelSize, 2, isValue: true);

            // ════════════════════════════════
            // panelRatio - شريط التوفير المرئي
            // ════════════════════════════════
            BuildSectionPanel(this.panelRatio, 1);

            this.lblRatioTitle.Text = "📊 نسبة التوفير";
            BuildSectionTitle(this.lblRatioTitle, this.panelRatio);

            this.lblRatioOriginal.Text = "الأصلي";
            this.lblRatioOriginal.AutoSize = true;
            this.lblRatioOriginal.Location = new System.Drawing.Point(10, 45);
            this.lblRatioOriginal.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.panelBar.Size = new System.Drawing.Size(510, 30);
            this.panelBar.Location = new System.Drawing.Point(10, 65);
            this.panelBar.BackColor = System.Drawing.Color.FromArgb(50, 50, 50);

            this.panelBarFill.Size = new System.Drawing.Size(0, 30);
            this.panelBarFill.Location = new System.Drawing.Point(0, 0);
            this.panelBarFill.BackColor = System.Drawing.Color.FromArgb(0, 173, 239);

            this.panelBar.Controls.Add(this.panelBarFill);

            this.lblRatioPercent.Text = "0%";
            this.lblRatioPercent.Font = new System.Drawing.Font("Segoe UI", 12f, System.Drawing.FontStyle.Bold);
            this.lblRatioPercent.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            this.lblRatioPercent.AutoSize = true;
            this.lblRatioPercent.Location = new System.Drawing.Point(10, 100);

            this.lblRatioSaved.Text = "تم توفيره";
            this.lblRatioSaved.AutoSize = true;
            this.lblRatioSaved.Location = new System.Drawing.Point(100, 105);
            this.lblRatioSaved.ForeColor = System.Drawing.Color.FromArgb(150, 150, 150);

            this.panelRatio.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.lblRatioTitle, this.lblRatioOriginal,
                this.panelBar, this.lblRatioPercent, this.lblRatioSaved
            });

            // ════════════════════════════════
            // panelTime - الوقت
            // ════════════════════════════════
            BuildSectionPanel(this.panelTime, 2);

            this.lblTimeTitle.Text = "⏱️ الوقت";
            BuildSectionTitle(this.lblTimeTitle, this.panelTime);

            BuildRow(this.lblElapsedKey, "الزمن المستغرق:", this.panelTime, 0);
            BuildRow(this.lblElapsedVal, "---", this.panelTime, 0, isValue: true);
            BuildRow(this.lblStartKey, "وقت البداية:", this.panelTime, 1);
            BuildRow(this.lblStartVal, "---", this.panelTime, 1, isValue: true);
            BuildRow(this.lblEndKey, "وقت الانتهاء:", this.panelTime, 2);
            BuildRow(this.lblEndVal, "---", this.panelTime, 2, isValue: true);

            // ════════════════════════════════
            // panelAlgo - الخوارزمية
            // ════════════════════════════════
            BuildSectionPanel(this.panelAlgo, 3);

            this.lblAlgoTitle.Text = "⚙️ الخوارزمية والإعدادات";
            BuildSectionTitle(this.lblAlgoTitle, this.panelAlgo);

            BuildRow(this.lblAlgoNameKey, "الخوارزمية:", this.panelAlgo, 0);
            BuildRow(this.lblAlgoNameVal, "---", this.panelAlgo, 0, isValue: true);
            BuildRow(this.lblSampleRateKey, "معدل العينات:", this.panelAlgo, 1);
            BuildRow(this.lblSampleRateVal, "---", this.panelAlgo, 1, isValue: true);
            BuildRow(this.lblLevelsKey, "مستويات التكميم:", this.panelAlgo, 2);
            BuildRow(this.lblLevelsVal, "---", this.panelAlgo, 2, isValue: true);
            BuildRow(this.lblBitsKey, "بت لكل عينة:", this.panelAlgo, 3);
            BuildRow(this.lblBitsVal, "---", this.panelAlgo, 3, isValue: true);
            BuildRow(this.lblDeltaStepKey, "خطوة دلتا:", this.panelAlgo, 4);
            BuildRow(this.lblDeltaStepVal, "---", this.panelAlgo, 4, isValue: true);
            BuildRow(this.lblStepUpKey, "Step Up:", this.panelAlgo, 5);
            BuildRow(this.lblStepUpVal, "---", this.panelAlgo, 5, isValue: true);
            BuildRow(this.lblStepDownKey, "Step Down:", this.panelAlgo, 6);
            BuildRow(this.lblStepDownVal, "---", this.panelAlgo, 6, isValue: true);

            // إضافة الأقسام لـ panelContent
            this.panelContent.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                this.panelSize,
                this.panelRatio,
                this.panelTime,
                this.panelAlgo
            });

            // ════════════════════════════════
            // bottomPanel - الأزرار
            // ════════════════════════════════
            this.bottomPanel.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.bottomPanel.Height = 60;
            this.bottomPanel.BackColor = System.Drawing.Color.FromArgb(25, 25, 25);

            this.btnExport.Text = "📄 تصدير كـ TXT";
            this.btnExport.Size = new System.Drawing.Size(140, 38);
            this.btnExport.Location = new System.Drawing.Point(15, 11);
            StyleButton(this.btnExport, System.Drawing.Color.FromArgb(0, 122, 204));

            this.btnClose.Text = "✖ إغلاق";
            this.btnClose.Size = new System.Drawing.Size(110, 38);
            this.btnClose.Location = new System.Drawing.Point(165, 11);
            StyleButton(this.btnClose, System.Drawing.Color.FromArgb(70, 70, 70));

            this.bottomPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.btnExport, this.btnClose });

            // إضافة كل شيء للنافذة
            this.mainPanel.Controls.AddRange(new System.Windows.Forms.Control[]
            { this.lblTitle, this.lblSubTitle, this.panelContent });

            this.Controls.Add(this.mainPanel);
            this.Controls.Add(this.bottomPanel);

            this.ResumeLayout(false);
        }

        // ─── دوال مساعدة للبناء ───

        private void BuildSectionPanel(System.Windows.Forms.Panel panel, int index)
        {
            panel.Size = new System.Drawing.Size(530, index == 1 ? 135 : index == 3 ? 210 : 115);
            panel.Location = new System.Drawing.Point(0, index == 0 ? 0
                                                        : index == 1 ? 120
                                                        : index == 2 ? 260
                                                        : 380);
            panel.BackColor = System.Drawing.Color.FromArgb(40, 40, 40);
            panel.Padding = new System.Windows.Forms.Padding(10);
        }

        private void BuildSectionTitle(System.Windows.Forms.Label lbl,
                                        System.Windows.Forms.Panel parent)
        {
            lbl.Font = new System.Drawing.Font("Segoe UI", 10f, System.Drawing.FontStyle.Bold);
            lbl.ForeColor = System.Drawing.Color.FromArgb(0, 173, 239);
            lbl.AutoSize = false;
            lbl.Size = new System.Drawing.Size(510, 25);
            lbl.Location = new System.Drawing.Point(10, 8);
            parent.Controls.Add(lbl);
        }

        private void BuildRow(System.Windows.Forms.Label lbl, string text,
                               System.Windows.Forms.Panel parent, int rowIndex,
                               bool isValue = false)
        {
            lbl.Text = text;
            lbl.AutoSize = false;
            lbl.Size = new System.Drawing.Size(isValue ? 270 : 180, 22);
            lbl.Location = new System.Drawing.Point(isValue ? 200 : 10, 38 + rowIndex * 24);
            lbl.ForeColor = isValue
                ? System.Drawing.Color.White
                : System.Drawing.Color.FromArgb(150, 150, 150);
            parent.Controls.Add(lbl);
        }

        private void StyleButton(System.Windows.Forms.Button btn,
                                  System.Drawing.Color color)
        {
            btn.BackColor = color;
            btn.ForeColor = System.Drawing.Color.White;
            btn.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            btn.FlatAppearance.BorderSize = 0;
            btn.Font = new System.Drawing.Font("Segoe UI", 9f);
            btn.Cursor = System.Windows.Forms.Cursors.Hand;
        }

        // ─── تعريف المتغيرات ───
        private System.Windows.Forms.Panel mainPanel;
        private System.Windows.Forms.Panel panelContent;
        private System.Windows.Forms.Panel bottomPanel;
        private System.Windows.Forms.Panel panelSize;
        private System.Windows.Forms.Panel panelTime;
        private System.Windows.Forms.Panel panelAlgo;
        private System.Windows.Forms.Panel panelRatio;
        private System.Windows.Forms.Panel panelBar;
        private System.Windows.Forms.Panel panelBarFill;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubTitle;
        private System.Windows.Forms.Label lblSizeTitle;
        private System.Windows.Forms.Label lblOriginalSizeKey;
        private System.Windows.Forms.Label lblOriginalSizeVal;
        private System.Windows.Forms.Label lblCompressedSizeKey;
        private System.Windows.Forms.Label lblCompressedSizeVal;
        private System.Windows.Forms.Label lblSavingKey;
        private System.Windows.Forms.Label lblSavingVal;
        private System.Windows.Forms.Label lblRatioTitle;
        private System.Windows.Forms.Label lblRatioOriginal;
        private System.Windows.Forms.Label lblRatioSaved;
        private System.Windows.Forms.Label lblRatioPercent;
        private System.Windows.Forms.Label lblTimeTitle;
        private System.Windows.Forms.Label lblElapsedKey;
        private System.Windows.Forms.Label lblElapsedVal;
        private System.Windows.Forms.Label lblStartKey;
        private System.Windows.Forms.Label lblStartVal;
        private System.Windows.Forms.Label lblEndKey;
        private System.Windows.Forms.Label lblEndVal;
        private System.Windows.Forms.Label lblAlgoTitle;
        private System.Windows.Forms.Label lblAlgoNameKey;
        private System.Windows.Forms.Label lblAlgoNameVal;
        private System.Windows.Forms.Label lblSampleRateKey;
        private System.Windows.Forms.Label lblSampleRateVal;
        private System.Windows.Forms.Label lblLevelsKey;
        private System.Windows.Forms.Label lblLevelsVal;
        private System.Windows.Forms.Label lblBitsKey;
        private System.Windows.Forms.Label lblBitsVal;
        private System.Windows.Forms.Label lblDeltaStepKey;
        private System.Windows.Forms.Label lblDeltaStepVal;
        private System.Windows.Forms.Label lblStepUpKey;
        private System.Windows.Forms.Label lblStepUpVal;
        private System.Windows.Forms.Label lblStepDownKey;
        private System.Windows.Forms.Label lblStepDownVal;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnExport;
    }
}