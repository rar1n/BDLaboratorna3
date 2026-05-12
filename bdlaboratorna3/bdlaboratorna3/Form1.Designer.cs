namespace bdlaboratorna3
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle5 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle6 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle7 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle8 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle9 = new DataGridViewCellStyle();
            menuStrip1 = new MenuStrip();
            файлToolStripMenuItem = new ToolStripMenuItem();
            вихідToolStripMenuItem = new ToolStripMenuItem();
            базаДанихToolStripMenuItem = new ToolStripMenuItem();
            оновитиToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            abTariff = new ComboBox();
            label11 = new Label();
            label5 = new Label();
            abIntM = new TextBox();
            abICM = new TextBox();
            abCtM = new TextBox();
            label4 = new Label();
            label3 = new Label();
            abPhone = new TextBox();
            label2 = new Label();
            abName = new TextBox();
            label1 = new Label();
            btnDelAbonent = new Button();
            dgvAbonents = new DataGridView();
            btnAddAbonent = new Button();
            btnUpdAbonent = new Button();
            groupBox2 = new GroupBox();
            ptDay = new DateTimePicker();
            label12 = new Label();
            ptBank = new TextBox();
            label10 = new Label();
            label6 = new Label();
            ptInternational = new TextBox();
            label7 = new Label();
            label8 = new Label();
            ptInterCity = new TextBox();
            ptPhone = new TextBox();
            label9 = new Label();
            ptCity = new TextBox();
            btnDelPayment = new Button();
            dgvPayments = new DataGridView();
            btnAddPayment = new Button();
            btnUpdPayment = new Button();
            groupBox3 = new GroupBox();
            label13 = new Label();
            trName = new TextBox();
            label14 = new Label();
            trPaymAmount = new TextBox();
            btnDelTrf = new Button();
            dgvTariffs = new DataGridView();
            btnAddTrf = new Button();
            btnUpdTrf = new Button();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAbonents).BeginInit();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).BeginInit();
            groupBox3.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTariffs).BeginInit();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { файлToolStripMenuItem, базаДанихToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1072, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // файлToolStripMenuItem
            // 
            файлToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { вихідToolStripMenuItem });
            файлToolStripMenuItem.Name = "файлToolStripMenuItem";
            файлToolStripMenuItem.Size = new Size(48, 20);
            файлToolStripMenuItem.Text = "Файл";
            // 
            // вихідToolStripMenuItem
            // 
            вихідToolStripMenuItem.Name = "вихідToolStripMenuItem";
            вихідToolStripMenuItem.Size = new Size(102, 22);
            вихідToolStripMenuItem.Text = "Вихід";
            вихідToolStripMenuItem.Click += вихідToolStripMenuItem_Click;
            // 
            // базаДанихToolStripMenuItem
            // 
            базаДанихToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { оновитиToolStripMenuItem });
            базаДанихToolStripMenuItem.Name = "базаДанихToolStripMenuItem";
            базаДанихToolStripMenuItem.Size = new Size(77, 20);
            базаДанихToolStripMenuItem.Text = "База даних";
            // 
            // оновитиToolStripMenuItem
            // 
            оновитиToolStripMenuItem.Name = "оновитиToolStripMenuItem";
            оновитиToolStripMenuItem.Size = new Size(122, 22);
            оновитиToolStripMenuItem.Text = "Оновити";
            оновитиToolStripMenuItem.Click += оновитиToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(abTariff);
            groupBox1.Controls.Add(label11);
            groupBox1.Controls.Add(label5);
            groupBox1.Controls.Add(abIntM);
            groupBox1.Controls.Add(abICM);
            groupBox1.Controls.Add(abCtM);
            groupBox1.Controls.Add(label4);
            groupBox1.Controls.Add(label3);
            groupBox1.Controls.Add(abPhone);
            groupBox1.Controls.Add(label2);
            groupBox1.Controls.Add(abName);
            groupBox1.Controls.Add(label1);
            groupBox1.Controls.Add(btnDelAbonent);
            groupBox1.Controls.Add(dgvAbonents);
            groupBox1.Controls.Add(btnAddAbonent);
            groupBox1.Controls.Add(btnUpdAbonent);
            groupBox1.Location = new Point(12, 36);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(1047, 313);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Абоненти";
            // 
            // abTariff
            // 
            abTariff.FormattingEnabled = true;
            abTariff.Location = new Point(919, 164);
            abTariff.Name = "abTariff";
            abTariff.Size = new Size(121, 23);
            abTariff.TabIndex = 15;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Location = new Point(783, 167);
            label11.Name = "label11";
            label11.Size = new Size(46, 15);
            label11.TabIndex = 14;
            label11.Text = "Тариф:";
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(783, 138);
            label5.Name = "label5";
            label5.Size = new Size(130, 15);
            label5.TabIndex = 12;
            label5.Text = "Міжнародні хв. (борг):";
            // 
            // abIntM
            // 
            abIntM.Location = new Point(919, 135);
            abIntM.Name = "abIntM";
            abIntM.Size = new Size(122, 23);
            abIntM.TabIndex = 11;
            // 
            // abICM
            // 
            abICM.Location = new Point(909, 106);
            abICM.Name = "abICM";
            abICM.Size = new Size(132, 23);
            abICM.TabIndex = 10;
            // 
            // abCtM
            // 
            abCtM.Location = new Point(888, 77);
            abCtM.Name = "abCtM";
            abCtM.Size = new Size(153, 23);
            abCtM.TabIndex = 9;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Location = new Point(783, 109);
            label4.Name = "label4";
            label4.Size = new Size(120, 15);
            label4.TabIndex = 8;
            label4.Text = "Міжміські хв. (борг):";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(783, 80);
            label3.Name = "label3";
            label3.Size = new Size(99, 15);
            label3.TabIndex = 7;
            label3.Text = "Міські хв. (борг):";
            // 
            // abPhone
            // 
            abPhone.Location = new Point(893, 48);
            abPhone.Name = "abPhone";
            abPhone.Size = new Size(148, 23);
            abPhone.TabIndex = 6;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(783, 51);
            label2.Name = "label2";
            label2.Size = new Size(104, 15);
            label2.TabIndex = 5;
            label2.Text = "Номер телефону:";
            // 
            // abName
            // 
            abName.Location = new Point(824, 19);
            abName.Name = "abName";
            abName.Size = new Size(217, 23);
            abName.TabIndex = 4;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Location = new Point(783, 22);
            label1.Name = "label1";
            label1.Size = new Size(35, 15);
            label1.TabIndex = 3;
            label1.Text = "П.І.Б:";
            // 
            // btnDelAbonent
            // 
            btnDelAbonent.Location = new Point(783, 273);
            btnDelAbonent.Name = "btnDelAbonent";
            btnDelAbonent.Size = new Size(258, 33);
            btnDelAbonent.TabIndex = 2;
            btnDelAbonent.Text = "Видалити абонента";
            btnDelAbonent.UseVisualStyleBackColor = true;
            btnDelAbonent.Click += btnDelAbonent_Click;
            // 
            // dgvAbonents
            // 
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = SystemColors.Control;
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dgvAbonents.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dgvAbonents.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = SystemColors.Window;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle2.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle2.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dgvAbonents.DefaultCellStyle = dataGridViewCellStyle2;
            dgvAbonents.Location = new Point(6, 22);
            dgvAbonents.Name = "dgvAbonents";
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = SystemColors.Control;
            dataGridViewCellStyle3.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle3.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dgvAbonents.RowHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dgvAbonents.Size = new Size(761, 284);
            dgvAbonents.TabIndex = 0;
            // 
            // btnAddAbonent
            // 
            btnAddAbonent.Location = new Point(783, 195);
            btnAddAbonent.Name = "btnAddAbonent";
            btnAddAbonent.Size = new Size(258, 33);
            btnAddAbonent.TabIndex = 0;
            btnAddAbonent.Text = "Додати абонента";
            btnAddAbonent.UseVisualStyleBackColor = true;
            btnAddAbonent.Click += btnAddAbonent_Click;
            // 
            // btnUpdAbonent
            // 
            btnUpdAbonent.Location = new Point(783, 234);
            btnUpdAbonent.Name = "btnUpdAbonent";
            btnUpdAbonent.Size = new Size(258, 33);
            btnUpdAbonent.TabIndex = 1;
            btnUpdAbonent.Text = "Оновити абонента";
            btnUpdAbonent.UseVisualStyleBackColor = true;
            btnUpdAbonent.Click += btnUpdAbonent_Click;
            // 
            // groupBox2
            // 
            groupBox2.Controls.Add(ptDay);
            groupBox2.Controls.Add(label12);
            groupBox2.Controls.Add(ptBank);
            groupBox2.Controls.Add(label10);
            groupBox2.Controls.Add(label6);
            groupBox2.Controls.Add(ptInternational);
            groupBox2.Controls.Add(label7);
            groupBox2.Controls.Add(label8);
            groupBox2.Controls.Add(ptInterCity);
            groupBox2.Controls.Add(ptPhone);
            groupBox2.Controls.Add(label9);
            groupBox2.Controls.Add(ptCity);
            groupBox2.Controls.Add(btnDelPayment);
            groupBox2.Controls.Add(dgvPayments);
            groupBox2.Controls.Add(btnAddPayment);
            groupBox2.Controls.Add(btnUpdPayment);
            groupBox2.Location = new Point(12, 355);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(1047, 313);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Платежі";
            // 
            // ptDay
            // 
            ptDay.Location = new Point(875, 48);
            ptDay.Name = "ptDay";
            ptDay.Size = new Size(166, 23);
            ptDay.TabIndex = 16;
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Location = new Point(783, 51);
            label12.Name = "label12";
            label12.Size = new Size(84, 15);
            label12.TabIndex = 16;
            label12.Text = "Дата платежу:";
            // 
            // ptBank
            // 
            ptBank.Location = new Point(875, 164);
            ptBank.Name = "ptBank";
            ptBank.Size = new Size(165, 23);
            ptBank.TabIndex = 14;
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Location = new Point(783, 167);
            label10.Name = "label10";
            label10.Size = new Size(86, 15);
            label10.TabIndex = 13;
            label10.Text = "Банк. рахунок:";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Location = new Point(783, 138);
            label6.Name = "label6";
            label6.Size = new Size(161, 15);
            label6.TabIndex = 12;
            label6.Text = "Оплачено за міжнародні хв:";
            // 
            // ptInternational
            // 
            ptInternational.Location = new Point(949, 135);
            ptInternational.Name = "ptInternational";
            ptInternational.Size = new Size(91, 23);
            ptInternational.TabIndex = 11;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Location = new Point(783, 109);
            label7.Name = "label7";
            label7.Size = new Size(154, 15);
            label7.TabIndex = 8;
            label7.Text = "Оплачено за міжміські хв.:";
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Location = new Point(783, 80);
            label8.Name = "label8";
            label8.Size = new Size(130, 15);
            label8.TabIndex = 7;
            label8.Text = "Оплачено за міські хв:";
            // 
            // ptInterCity
            // 
            ptInterCity.Location = new Point(943, 106);
            ptInterCity.Name = "ptInterCity";
            ptInterCity.Size = new Size(98, 23);
            ptInterCity.TabIndex = 10;
            // 
            // ptPhone
            // 
            ptPhone.Location = new Point(893, 19);
            ptPhone.Name = "ptPhone";
            ptPhone.Size = new Size(148, 23);
            ptPhone.TabIndex = 6;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Location = new Point(783, 22);
            label9.Name = "label9";
            label9.Size = new Size(104, 15);
            label9.TabIndex = 5;
            label9.Text = "Номер телефону:";
            // 
            // ptCity
            // 
            ptCity.Location = new Point(919, 77);
            ptCity.Name = "ptCity";
            ptCity.Size = new Size(122, 23);
            ptCity.TabIndex = 9;
            // 
            // btnDelPayment
            // 
            btnDelPayment.Location = new Point(783, 273);
            btnDelPayment.Name = "btnDelPayment";
            btnDelPayment.Size = new Size(258, 33);
            btnDelPayment.TabIndex = 2;
            btnDelPayment.Text = "Видалити платіж";
            btnDelPayment.UseVisualStyleBackColor = true;
            btnDelPayment.Click += btnDelPayment_Click;
            // 
            // dgvPayments
            // 
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = SystemColors.Control;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle4.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle4.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle4.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.True;
            dgvPayments.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle4;
            dgvPayments.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle5.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = SystemColors.Window;
            dataGridViewCellStyle5.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle5.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle5.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle5.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle5.WrapMode = DataGridViewTriState.False;
            dgvPayments.DefaultCellStyle = dataGridViewCellStyle5;
            dgvPayments.Location = new Point(6, 22);
            dgvPayments.Name = "dgvPayments";
            dataGridViewCellStyle6.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = SystemColors.Control;
            dataGridViewCellStyle6.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle6.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle6.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle6.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle6.WrapMode = DataGridViewTriState.True;
            dgvPayments.RowHeadersDefaultCellStyle = dataGridViewCellStyle6;
            dgvPayments.Size = new Size(761, 284);
            dgvPayments.TabIndex = 0;
            // 
            // btnAddPayment
            // 
            btnAddPayment.Location = new Point(782, 195);
            btnAddPayment.Name = "btnAddPayment";
            btnAddPayment.Size = new Size(258, 33);
            btnAddPayment.TabIndex = 0;
            btnAddPayment.Text = "Додати платіж";
            btnAddPayment.UseVisualStyleBackColor = true;
            btnAddPayment.Click += btnAddPayment_Click;
            // 
            // btnUpdPayment
            // 
            btnUpdPayment.Location = new Point(783, 234);
            btnUpdPayment.Name = "btnUpdPayment";
            btnUpdPayment.Size = new Size(258, 33);
            btnUpdPayment.TabIndex = 1;
            btnUpdPayment.Text = "Оновити платіж";
            btnUpdPayment.UseVisualStyleBackColor = true;
            btnUpdPayment.Click += btnUpdPayment_Click;
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(label13);
            groupBox3.Controls.Add(trName);
            groupBox3.Controls.Add(label14);
            groupBox3.Controls.Add(trPaymAmount);
            groupBox3.Controls.Add(btnDelTrf);
            groupBox3.Controls.Add(dgvTariffs);
            groupBox3.Controls.Add(btnAddTrf);
            groupBox3.Controls.Add(btnUpdTrf);
            groupBox3.Location = new Point(12, 674);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(1047, 207);
            groupBox3.TabIndex = 13;
            groupBox3.TabStop = false;
            groupBox3.Text = "Тарифи";
            // 
            // label13
            // 
            label13.AutoSize = true;
            label13.Location = new Point(783, 60);
            label13.Name = "label13";
            label13.Size = new Size(89, 15);
            label13.TabIndex = 7;
            label13.Text = "Розмір сплати:";
            // 
            // trName
            // 
            trName.Location = new Point(874, 19);
            trName.Name = "trName";
            trName.Size = new Size(167, 23);
            trName.TabIndex = 6;
            // 
            // label14
            // 
            label14.AutoSize = true;
            label14.Location = new Point(783, 22);
            label14.Name = "label14";
            label14.Size = new Size(85, 15);
            label14.TabIndex = 5;
            label14.Text = "Назва тарифу:";
            // 
            // trPaymAmount
            // 
            trPaymAmount.Location = new Point(887, 57);
            trPaymAmount.Name = "trPaymAmount";
            trPaymAmount.Size = new Size(154, 23);
            trPaymAmount.TabIndex = 9;
            // 
            // btnDelTrf
            // 
            btnDelTrf.Location = new Point(783, 167);
            btnDelTrf.Name = "btnDelTrf";
            btnDelTrf.Size = new Size(258, 33);
            btnDelTrf.TabIndex = 2;
            btnDelTrf.Text = "Видалити тариф";
            btnDelTrf.UseVisualStyleBackColor = true;
            btnDelTrf.Click += btnDelTrf_Click;
            // 
            // dgvTariffs
            // 
            dataGridViewCellStyle7.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle7.BackColor = SystemColors.Control;
            dataGridViewCellStyle7.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle7.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle7.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle7.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle7.WrapMode = DataGridViewTriState.True;
            dgvTariffs.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle7;
            dgvTariffs.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dataGridViewCellStyle8.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle8.BackColor = SystemColors.Window;
            dataGridViewCellStyle8.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle8.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle8.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle8.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle8.WrapMode = DataGridViewTriState.False;
            dgvTariffs.DefaultCellStyle = dataGridViewCellStyle8;
            dgvTariffs.Location = new Point(6, 22);
            dgvTariffs.Name = "dgvTariffs";
            dataGridViewCellStyle9.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle9.BackColor = SystemColors.Control;
            dataGridViewCellStyle9.Font = new Font("Segoe UI", 9F);
            dataGridViewCellStyle9.ForeColor = SystemColors.WindowText;
            dataGridViewCellStyle9.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle9.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle9.WrapMode = DataGridViewTriState.True;
            dgvTariffs.RowHeadersDefaultCellStyle = dataGridViewCellStyle9;
            dgvTariffs.Size = new Size(761, 178);
            dgvTariffs.TabIndex = 0;
            // 
            // btnAddTrf
            // 
            btnAddTrf.Location = new Point(783, 89);
            btnAddTrf.Name = "btnAddTrf";
            btnAddTrf.Size = new Size(258, 33);
            btnAddTrf.TabIndex = 0;
            btnAddTrf.Text = "Додати тариф";
            btnAddTrf.UseVisualStyleBackColor = true;
            btnAddTrf.Click += btnAddTrf_Click;
            // 
            // btnUpdTrf
            // 
            btnUpdTrf.Location = new Point(783, 128);
            btnUpdTrf.Name = "btnUpdTrf";
            btnUpdTrf.Size = new Size(258, 33);
            btnUpdTrf.TabIndex = 1;
            btnUpdTrf.Text = "Оновити тариф";
            btnUpdTrf.UseVisualStyleBackColor = true;
            btnUpdTrf.Click += btnUpdTrf_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1072, 891);
            Controls.Add(groupBox3);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            Font = new Font("Segoe UI", 9F);
            Name = "Form1";
            Text = "Лабораторна робота №3. Сплати за телефон.";
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvAbonents).EndInit();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayments).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvTariffs).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem файлToolStripMenuItem;
        private ToolStripMenuItem вихідToolStripMenuItem;
        private ToolStripMenuItem базаДанихToolStripMenuItem;
        private ToolStripMenuItem оновитиToolStripMenuItem;
        private GroupBox groupBox1;
        private Button btnDelAbonent;
        private Button btnAddAbonent;
        private Button btnUpdAbonent;
        private DataGridView dgvAbonents;
        private Label label1;
        private Label label4;
        private Label label3;
        private TextBox abPhone;
        private Label label2;
        private TextBox abName;
        private Label label5;
        private TextBox abIntM;
        private TextBox abICM;
        private TextBox abCtM;
        private GroupBox groupBox2;
        private Label label6;
        private TextBox ptInternational;
        private TextBox ptInterCity;
        private TextBox ptCity;
        private Label label7;
        private Label label8;
        private TextBox ptPhone;
        private Label label9;
        private Button btnDelPayment;
        private DataGridView dgvPayments;
        private Button btnAddPayment;
        private Button btnUpdPayment;
        private Label label11;
        private GroupBox groupBox3;
        private Label label13;
        private TextBox trName;
        private Label label14;
        private TextBox trPaymAmount;
        private Button btnDelTrf;
        private DataGridView dgvTariffs;
        private Button btnAddTrf;
        private Button btnUpdTrf;
        private ComboBox abTariff;
        private TextBox ptBank;
        private Label label10;
        private Label label12;
        private DateTimePicker ptDay;
    }
}
