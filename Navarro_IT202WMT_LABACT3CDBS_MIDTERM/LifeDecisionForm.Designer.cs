namespace Navarro_IT202WMT_LABACT3CDBS_MIDTERM
{
    partial class LifeDecisionForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblBudget = new System.Windows.Forms.Label();
            this.txtBudget = new System.Windows.Forms.TextBox();
            this.lblCost = new System.Windows.Forms.Label();
            this.txtCost = new System.Windows.Forms.TextBox();
            this.lblUrgency = new System.Windows.Forms.Label();
            this.cmbUrgency = new System.Windows.Forms.ComboBox();
            this.lblImportance = new System.Windows.Forms.Label();
            this.nudImportance = new System.Windows.Forms.NumericUpDown();
            this.lblRisk = new System.Windows.Forms.Label();
            this.cmbRisk = new System.Windows.Forms.ComboBox();
            this.btnEvaluate = new System.Windows.Forms.Button();
            this.btnReset = new System.Windows.Forms.Button();
            this.grpResults = new System.Windows.Forms.GroupBox();
            this.lblExplanationLabel = new System.Windows.Forms.Label();
            this.lblExplanationResult = new System.Windows.Forms.Label();
            this.lblDecisionLabel = new System.Windows.Forms.Label();
            this.lblDecisionResult = new System.Windows.Forms.Label();
            this.lblRiskLabel = new System.Windows.Forms.Label();
            this.lblRiskResult = new System.Windows.Forms.Label();
            this.lblPriorityLabel = new System.Windows.Forms.Label();
            this.lblPriorityResult = new System.Windows.Forms.Label();
            this.lblAffordabilityLabel = new System.Windows.Forms.Label();
            this.lblAffordabilityResult = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.nudImportance)).BeginInit();
            this.grpResults.SuspendLayout();
            this.SuspendLayout();

            this.lblTitle.AutoSize = false;
            this.lblTitle.Location = new System.Drawing.Point(12, 15);
            this.lblTitle.Size = new System.Drawing.Size(560, 35);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Text = "Life Decision Support System";
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;

            this.lblBudget.AutoSize = true;
            this.lblBudget.Location = new System.Drawing.Point(20, 70);
            this.lblBudget.Text = "Budget (₱):";
            this.lblBudget.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.txtBudget.Location = new System.Drawing.Point(160, 67);
            this.txtBudget.Size = new System.Drawing.Size(200, 22);
            this.txtBudget.Name = "txtBudget";
            this.txtBudget.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblCost.AutoSize = true;
            this.lblCost.Location = new System.Drawing.Point(20, 105);
            this.lblCost.Text = "Estimated Cost (₱):";
            this.lblCost.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.txtCost.Location = new System.Drawing.Point(160, 102);
            this.txtCost.Size = new System.Drawing.Size(200, 22);
            this.txtCost.Name = "txtCost";
            this.txtCost.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblUrgency.AutoSize = true;
            this.lblUrgency.Location = new System.Drawing.Point(20, 140);
            this.lblUrgency.Text = "Urgency Level:";
            this.lblUrgency.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.cmbUrgency.Location = new System.Drawing.Point(160, 137);
            this.cmbUrgency.Size = new System.Drawing.Size(200, 23);
            this.cmbUrgency.Name = "cmbUrgency";
            this.cmbUrgency.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbUrgency.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbUrgency.Items.AddRange(new object[] { "Low", "Medium", "High" });

            this.lblImportance.AutoSize = true;
            this.lblImportance.Location = new System.Drawing.Point(20, 175);
            this.lblImportance.Text = "Importance Level (1-10):";
            this.lblImportance.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.nudImportance.Location = new System.Drawing.Point(160, 173);
            this.nudImportance.Size = new System.Drawing.Size(80, 22);
            this.nudImportance.Name = "nudImportance";
            this.nudImportance.Minimum = 1;
            this.nudImportance.Maximum = 10;
            this.nudImportance.Value = 1;
            this.nudImportance.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblRisk.AutoSize = true;
            this.lblRisk.Location = new System.Drawing.Point(20, 210);
            this.lblRisk.Text = "Risk Level:";
            this.lblRisk.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.cmbRisk.Location = new System.Drawing.Point(160, 207);
            this.cmbRisk.Size = new System.Drawing.Size(200, 23);
            this.cmbRisk.Name = "cmbRisk";
            this.cmbRisk.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRisk.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.cmbRisk.Items.AddRange(new object[] { "Low", "Medium", "High" });

            this.btnEvaluate.Location = new System.Drawing.Point(160, 250);
            this.btnEvaluate.Size = new System.Drawing.Size(110, 32);
            this.btnEvaluate.Name = "btnEvaluate";
            this.btnEvaluate.Text = "Evaluate";
            this.btnEvaluate.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEvaluate.BackColor = System.Drawing.Color.SteelBlue;
            this.btnEvaluate.ForeColor = System.Drawing.Color.White;
            this.btnEvaluate.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEvaluate.Click += new System.EventHandler(this.btnEvaluate_Click);

            this.btnReset.Location = new System.Drawing.Point(280, 250);
            this.btnReset.Size = new System.Drawing.Size(80, 32);
            this.btnReset.Name = "btnReset";
            this.btnReset.Text = "Reset";
            this.btnReset.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.btnReset.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnReset.Click += new System.EventHandler(this.btnReset_Click);

            this.grpResults.Location = new System.Drawing.Point(12, 300);
            this.grpResults.Size = new System.Drawing.Size(560, 220);
            this.grpResults.Name = "grpResults";
            this.grpResults.Text = "Evaluation Results";
            this.grpResults.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblAffordabilityLabel.AutoSize = true;
            this.lblAffordabilityLabel.Location = new System.Drawing.Point(15, 30);
            this.lblAffordabilityLabel.Text = "Affordability:";
            this.lblAffordabilityLabel.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblAffordabilityResult.AutoSize = true;
            this.lblAffordabilityResult.Location = new System.Drawing.Point(180, 30);
            this.lblAffordabilityResult.Text = "-";
            this.lblAffordabilityResult.Name = "lblAffordabilityResult";
            this.lblAffordabilityResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblPriorityLabel.AutoSize = true;
            this.lblPriorityLabel.Location = new System.Drawing.Point(15, 60);
            this.lblPriorityLabel.Text = "Priority Score:";
            this.lblPriorityLabel.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblPriorityResult.AutoSize = true;
            this.lblPriorityResult.Location = new System.Drawing.Point(180, 60);
            this.lblPriorityResult.Text = "-";
            this.lblPriorityResult.Name = "lblPriorityResult";
            this.lblPriorityResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblRiskLabel.AutoSize = true;
            this.lblRiskLabel.Location = new System.Drawing.Point(15, 90);
            this.lblRiskLabel.Text = "Risk Evaluation:";
            this.lblRiskLabel.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblRiskResult.AutoSize = true;
            this.lblRiskResult.Location = new System.Drawing.Point(180, 90);
            this.lblRiskResult.Text = "-";
            this.lblRiskResult.Name = "lblRiskResult";
            this.lblRiskResult.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);

            this.lblDecisionLabel.AutoSize = true;
            this.lblDecisionLabel.Location = new System.Drawing.Point(15, 120);
            this.lblDecisionLabel.Text = "Final Decision:";
            this.lblDecisionLabel.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblDecisionResult.AutoSize = true;
            this.lblDecisionResult.Location = new System.Drawing.Point(180, 120);
            this.lblDecisionResult.Text = "-";
            this.lblDecisionResult.Name = "lblDecisionResult";
            this.lblDecisionResult.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);

            this.lblExplanationLabel.AutoSize = true;
            this.lblExplanationLabel.Location = new System.Drawing.Point(15, 155);
            this.lblExplanationLabel.Text = "Explanation:";
            this.lblExplanationLabel.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.lblExplanationResult.AutoSize = false;
            this.lblExplanationResult.Location = new System.Drawing.Point(180, 150);
            this.lblExplanationResult.Size = new System.Drawing.Size(365, 55);
            this.lblExplanationResult.Text = "-";
            this.lblExplanationResult.Name = "lblExplanationResult";
            this.lblExplanationResult.Font = new System.Drawing.Font("Segoe UI", 9F);

            this.grpResults.Controls.Add(this.lblAffordabilityLabel);
            this.grpResults.Controls.Add(this.lblAffordabilityResult);
            this.grpResults.Controls.Add(this.lblPriorityLabel);
            this.grpResults.Controls.Add(this.lblPriorityResult);
            this.grpResults.Controls.Add(this.lblRiskLabel);
            this.grpResults.Controls.Add(this.lblRiskResult);
            this.grpResults.Controls.Add(this.lblDecisionLabel);
            this.grpResults.Controls.Add(this.lblDecisionResult);
            this.grpResults.Controls.Add(this.lblExplanationLabel);
            this.grpResults.Controls.Add(this.lblExplanationResult);

            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(584, 535);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.lblBudget);
            this.Controls.Add(this.txtBudget);
            this.Controls.Add(this.lblCost);
            this.Controls.Add(this.txtCost);
            this.Controls.Add(this.lblUrgency);
            this.Controls.Add(this.cmbUrgency);
            this.Controls.Add(this.lblImportance);
            this.Controls.Add(this.nudImportance);
            this.Controls.Add(this.lblRisk);
            this.Controls.Add(this.cmbRisk);
            this.Controls.Add(this.btnEvaluate);
            this.Controls.Add(this.btnReset);
            this.Controls.Add(this.grpResults);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "LifeDecisionForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Life Decision Support System";
            ((System.ComponentModel.ISupportInitialize)(this.nudImportance)).EndInit();
            this.grpResults.ResumeLayout(false);
            this.grpResults.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblBudget;
        private System.Windows.Forms.TextBox txtBudget;
        private System.Windows.Forms.Label lblCost;
        private System.Windows.Forms.TextBox txtCost;
        private System.Windows.Forms.Label lblUrgency;
        private System.Windows.Forms.ComboBox cmbUrgency;
        private System.Windows.Forms.Label lblImportance;
        private System.Windows.Forms.NumericUpDown nudImportance;
        private System.Windows.Forms.Label lblRisk;
        private System.Windows.Forms.ComboBox cmbRisk;
        private System.Windows.Forms.Button btnEvaluate;
        private System.Windows.Forms.Button btnReset;
        private System.Windows.Forms.GroupBox grpResults;
        private System.Windows.Forms.Label lblAffordabilityLabel;
        private System.Windows.Forms.Label lblAffordabilityResult;
        private System.Windows.Forms.Label lblPriorityLabel;
        private System.Windows.Forms.Label lblPriorityResult;
        private System.Windows.Forms.Label lblRiskLabel;
        private System.Windows.Forms.Label lblRiskResult;
        private System.Windows.Forms.Label lblDecisionLabel;
        private System.Windows.Forms.Label lblDecisionResult;
        private System.Windows.Forms.Label lblExplanationLabel;
        private System.Windows.Forms.Label lblExplanationResult;
    }
}