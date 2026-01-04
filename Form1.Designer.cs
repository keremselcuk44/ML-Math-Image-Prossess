namespace MLImageClassifier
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
            this.picOriginal = new System.Windows.Forms.PictureBox();
            this.picProcessed = new System.Windows.Forms.PictureBox();
            this.btnLoadImage = new System.Windows.Forms.Button();
            this.btnProcessImage = new System.Windows.Forms.Button();
            this.btnExtractFeatures = new System.Windows.Forms.Button();
            this.btnTrainModel = new System.Windows.Forms.Button();
            this.btnPredictClass = new System.Windows.Forms.Button();
            this.lblOriginal = new System.Windows.Forms.Label();
            this.lblProcessed = new System.Windows.Forms.Label();
            this.lblFeatures = new System.Windows.Forms.Label();
            this.dgvFeatures = new System.Windows.Forms.DataGridView();
            this.colFeatureName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFeatureValue = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTraining = new System.Windows.Forms.Label();
            this.txtClassLabel = new System.Windows.Forms.TextBox();
            this.lblClassLabel = new System.Windows.Forms.Label();
            this.lblPrediction = new System.Windows.Forms.Label();
            this.lblPredictionValue = new System.Windows.Forms.Label();
            this.dgvTrainingData = new System.Windows.Forms.DataGridView();
            this.colLabel = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFeatures = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.lblTrainingData = new System.Windows.Forms.Label();
            this.openFileDialog = new System.Windows.Forms.OpenFileDialog();
            this.cmbProcessingType = new System.Windows.Forms.ComboBox();
            this.lblProcessingType = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeatures)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainingData)).BeginInit();
            this.SuspendLayout();
            // 
            // picOriginal
            // 
            this.picOriginal.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picOriginal.Location = new System.Drawing.Point(12, 35);
            this.picOriginal.Name = "picOriginal";
            this.picOriginal.Size = new System.Drawing.Size(300, 300);
            this.picOriginal.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picOriginal.TabIndex = 0;
            this.picOriginal.TabStop = false;
            // 
            // picProcessed
            // 
            this.picProcessed.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picProcessed.Location = new System.Drawing.Point(330, 35);
            this.picProcessed.Name = "picProcessed";
            this.picProcessed.Size = new System.Drawing.Size(300, 300);
            this.picProcessed.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picProcessed.TabIndex = 1;
            this.picProcessed.TabStop = false;
            // 
            // btnLoadImage
            // 
            this.btnLoadImage.Location = new System.Drawing.Point(12, 350);
            this.btnLoadImage.Name = "btnLoadImage";
            this.btnLoadImage.Size = new System.Drawing.Size(100, 30);
            this.btnLoadImage.TabIndex = 2;
            this.btnLoadImage.Text = "Görüntü Yükle";
            this.btnLoadImage.UseVisualStyleBackColor = true;
            this.btnLoadImage.Click += new System.EventHandler(this.btnLoadImage_Click);
            // 
            // btnProcessImage
            // 
            this.btnProcessImage.Location = new System.Drawing.Point(118, 350);
            this.btnProcessImage.Name = "btnProcessImage";
            this.btnProcessImage.Size = new System.Drawing.Size(100, 30);
            this.btnProcessImage.TabIndex = 3;
            this.btnProcessImage.Text = "Görüntüyü İşle";
            this.btnProcessImage.UseVisualStyleBackColor = true;
            this.btnProcessImage.Click += new System.EventHandler(this.btnProcessImage_Click);
            // 
            // btnExtractFeatures
            // 
            this.btnExtractFeatures.Location = new System.Drawing.Point(224, 350);
            this.btnExtractFeatures.Name = "btnExtractFeatures";
            this.btnExtractFeatures.Size = new System.Drawing.Size(100, 30);
            this.btnExtractFeatures.TabIndex = 4;
            this.btnExtractFeatures.Text = "Özellik Çıkar";
            this.btnExtractFeatures.UseVisualStyleBackColor = true;
            this.btnExtractFeatures.Click += new System.EventHandler(this.btnExtractFeatures_Click);
            // 
            // btnTrainModel
            // 
            this.btnTrainModel.Location = new System.Drawing.Point(330, 350);
            this.btnTrainModel.Name = "btnTrainModel";
            this.btnTrainModel.Size = new System.Drawing.Size(100, 30);
            this.btnTrainModel.TabIndex = 5;
            this.btnTrainModel.Text = "Modeli Eğit";
            this.btnTrainModel.UseVisualStyleBackColor = true;
            this.btnTrainModel.Click += new System.EventHandler(this.btnTrainModel_Click);
            // 
            // btnPredictClass
            // 
            this.btnPredictClass.Location = new System.Drawing.Point(436, 350);
            this.btnPredictClass.Name = "btnPredictClass";
            this.btnPredictClass.Size = new System.Drawing.Size(100, 30);
            this.btnPredictClass.TabIndex = 6;
            this.btnPredictClass.Text = "Sınıf Tahmin Et";
            this.btnPredictClass.UseVisualStyleBackColor = true;
            this.btnPredictClass.Click += new System.EventHandler(this.btnPredictClass_Click);
            // 
            // lblOriginal
            // 
            this.lblOriginal.AutoSize = true;
            this.lblOriginal.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblOriginal.Location = new System.Drawing.Point(12, 12);
            this.lblOriginal.Name = "lblOriginal";
            this.lblOriginal.Size = new System.Drawing.Size(95, 15);
            this.lblOriginal.TabIndex = 7;
            this.lblOriginal.Text = "Orijinal Görüntü:";
            // 
            // lblProcessed
            // 
            this.lblProcessed.AutoSize = true;
            this.lblProcessed.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblProcessed.Location = new System.Drawing.Point(330, 12);
            this.lblProcessed.Name = "lblProcessed";
            this.lblProcessed.Size = new System.Drawing.Size(100, 15);
            this.lblProcessed.TabIndex = 8;
            this.lblProcessed.Text = "İşlenmiş Görüntü:";
            // 
            // lblFeatures
            // 
            this.lblFeatures.AutoSize = true;
            this.lblFeatures.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblFeatures.Location = new System.Drawing.Point(12, 400);
            this.lblFeatures.Name = "lblFeatures";
            this.lblFeatures.Size = new System.Drawing.Size(99, 15);
            this.lblFeatures.TabIndex = 9;
            this.lblFeatures.Text = "Çıkarılan Özellikler:";
            // 
            // dgvFeatures
            // 
            this.dgvFeatures.AllowUserToAddRows = false;
            this.dgvFeatures.AllowUserToDeleteRows = false;
            this.dgvFeatures.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvFeatures.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colFeatureName,
            this.colFeatureValue});
            this.dgvFeatures.Location = new System.Drawing.Point(12, 418);
            this.dgvFeatures.Name = "dgvFeatures";
            this.dgvFeatures.ReadOnly = true;
            this.dgvFeatures.RowHeadersVisible = false;
            this.dgvFeatures.RowTemplate.Height = 25;
            this.dgvFeatures.Size = new System.Drawing.Size(300, 150);
            this.dgvFeatures.TabIndex = 10;
            // 
            // colFeatureName
            // 
            this.colFeatureName.HeaderText = "Özellik";
            this.colFeatureName.Name = "colFeatureName";
            this.colFeatureName.ReadOnly = true;
            this.colFeatureName.Width = 180;
            // 
            // colFeatureValue
            // 
            this.colFeatureValue.HeaderText = "Değer";
            this.colFeatureValue.Name = "colFeatureValue";
            this.colFeatureValue.ReadOnly = true;
            this.colFeatureValue.Width = 100;
            // 
            // lblTraining
            // 
            this.lblTraining.AutoSize = true;
            this.lblTraining.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTraining.Location = new System.Drawing.Point(330, 400);
            this.lblTraining.Name = "lblTraining";
            this.lblTraining.Size = new System.Drawing.Size(75, 15);
            this.lblTraining.TabIndex = 11;
            this.lblTraining.Text = "Eğitim Verileri:";
            // 
            // txtClassLabel
            // 
            this.txtClassLabel.Location = new System.Drawing.Point(542, 353);
            this.txtClassLabel.Name = "txtClassLabel";
            this.txtClassLabel.PlaceholderText = "örn: Koyu, Aydınlık";
            this.txtClassLabel.Size = new System.Drawing.Size(88, 23);
            this.txtClassLabel.TabIndex = 12;
            // 
            // lblClassLabel
            // 
            this.lblClassLabel.AutoSize = true;
            this.lblClassLabel.Location = new System.Drawing.Point(542, 335);
            this.lblClassLabel.Name = "lblClassLabel";
            this.lblClassLabel.Size = new System.Drawing.Size(66, 15);
            this.lblClassLabel.TabIndex = 13;
            this.lblClassLabel.Text = "Sınıf Etiketi:";
            // 
            // lblPrediction
            // 
            this.lblPrediction.AutoSize = true;
            this.lblPrediction.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPrediction.Location = new System.Drawing.Point(330, 390);
            this.lblPrediction.Name = "lblPrediction";
            this.lblPrediction.Size = new System.Drawing.Size(99, 15);
            this.lblPrediction.TabIndex = 14;
            this.lblPrediction.Text = "Tahmin Edilen Sınıf:";
            // 
            // lblPredictionValue
            // 
            this.lblPredictionValue.AutoSize = true;
            this.lblPredictionValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPredictionValue.ForeColor = System.Drawing.Color.Blue;
            this.lblPredictionValue.Location = new System.Drawing.Point(435, 386);
            this.lblPredictionValue.Name = "lblPredictionValue";
            this.lblPredictionValue.Size = new System.Drawing.Size(50, 21);
            this.lblPredictionValue.TabIndex = 15;
            this.lblPredictionValue.Text = "Yok";
            // 
            // dgvTrainingData
            // 
            this.dgvTrainingData.AllowUserToAddRows = false;
            this.dgvTrainingData.AllowUserToDeleteRows = false;
            this.dgvTrainingData.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTrainingData.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
            this.colLabel,
            this.colFeatures});
            this.dgvTrainingData.Location = new System.Drawing.Point(330, 418);
            this.dgvTrainingData.Name = "dgvTrainingData";
            this.dgvTrainingData.ReadOnly = true;
            this.dgvTrainingData.RowHeadersVisible = false;
            this.dgvTrainingData.RowTemplate.Height = 25;
            this.dgvTrainingData.Size = new System.Drawing.Size(300, 150);
            this.dgvTrainingData.TabIndex = 16;
            // 
            // colLabel
            // 
            this.colLabel.HeaderText = "Etiket";
            this.colLabel.Name = "colLabel";
            this.colLabel.ReadOnly = true;
            this.colLabel.Width = 100;
            // 
            // colFeatures
            // 
            this.colFeatures.HeaderText = "Özellikler";
            this.colFeatures.Name = "colFeatures";
            this.colFeatures.ReadOnly = true;
            this.colFeatures.Width = 180;
            // 
            // lblTrainingData
            // 
            this.lblTrainingData.AutoSize = true;
            this.lblTrainingData.Location = new System.Drawing.Point(330, 400);
            this.lblTrainingData.Name = "lblTrainingData";
            this.lblTrainingData.Size = new System.Drawing.Size(0, 15);
            this.lblTrainingData.TabIndex = 17;
            // 
            // openFileDialog
            // 
            this.openFileDialog.Filter = "Image files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All files|*.*";
            this.openFileDialog.Title = "Bir Görüntü Seçin";
            // 
            // cmbProcessingType
            // 
            this.cmbProcessingType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbProcessingType.FormattingEnabled = true;
            this.cmbProcessingType.Items.AddRange(new object[] {
            "Gri Tonlama",
            "Eşikleme",
            "Kenar Algılama"});
            this.cmbProcessingType.Location = new System.Drawing.Point(118, 386);
            this.cmbProcessingType.Name = "cmbProcessingType";
            this.cmbProcessingType.Size = new System.Drawing.Size(100, 23);
            this.cmbProcessingType.TabIndex = 18;
            this.cmbProcessingType.SelectedIndex = 0;
            // 
            // lblProcessingType
            // 
            this.lblProcessingType.AutoSize = true;
            this.lblProcessingType.Location = new System.Drawing.Point(12, 389);
            this.lblProcessingType.Name = "lblProcessingType";
            this.lblProcessingType.Size = new System.Drawing.Size(100, 15);
            this.lblProcessingType.TabIndex = 19;
            this.lblProcessingType.Text = "İşleme Türü:";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(642, 580);
            this.Controls.Add(this.lblProcessingType);
            this.Controls.Add(this.cmbProcessingType);
            this.Controls.Add(this.lblTrainingData);
            this.Controls.Add(this.dgvTrainingData);
            this.Controls.Add(this.lblPredictionValue);
            this.Controls.Add(this.lblPrediction);
            this.Controls.Add(this.lblClassLabel);
            this.Controls.Add(this.txtClassLabel);
            this.Controls.Add(this.lblTraining);
            this.Controls.Add(this.dgvFeatures);
            this.Controls.Add(this.lblFeatures);
            this.Controls.Add(this.lblProcessed);
            this.Controls.Add(this.lblOriginal);
            this.Controls.Add(this.btnPredictClass);
            this.Controls.Add(this.btnTrainModel);
            this.Controls.Add(this.btnExtractFeatures);
            this.Controls.Add(this.btnProcessImage);
            this.Controls.Add(this.btnLoadImage);
            this.Controls.Add(this.picProcessed);
            this.Controls.Add(this.picOriginal);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ML Görüntü Sınıflandırıcı - k-NN Sınıflandırma";
            ((System.ComponentModel.ISupportInitialize)(this.picOriginal)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.picProcessed)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvFeatures)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTrainingData)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.PictureBox picOriginal;
        private System.Windows.Forms.PictureBox picProcessed;
        private System.Windows.Forms.Button btnLoadImage;
        private System.Windows.Forms.Button btnProcessImage;
        private System.Windows.Forms.Button btnExtractFeatures;
        private System.Windows.Forms.Button btnTrainModel;
        private System.Windows.Forms.Button btnPredictClass;
        private System.Windows.Forms.Label lblOriginal;
        private System.Windows.Forms.Label lblProcessed;
        private System.Windows.Forms.Label lblFeatures;
        private System.Windows.Forms.DataGridView dgvFeatures;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFeatureName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFeatureValue;
        private System.Windows.Forms.Label lblTraining;
        private System.Windows.Forms.TextBox txtClassLabel;
        private System.Windows.Forms.Label lblClassLabel;
        private System.Windows.Forms.Label lblPrediction;
        private System.Windows.Forms.Label lblPredictionValue;
        private System.Windows.Forms.DataGridView dgvTrainingData;
        private System.Windows.Forms.DataGridViewTextBoxColumn colLabel;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFeatures;
        private System.Windows.Forms.Label lblTrainingData;
        private System.Windows.Forms.OpenFileDialog openFileDialog;
        private System.Windows.Forms.ComboBox cmbProcessingType;
        private System.Windows.Forms.Label lblProcessingType;
    }
}

