using System;
using System.Drawing;
using System.Windows.Forms;

namespace Navarro_IT202WMT_LABACT3CDBS_MIDTERM
{
    public partial class LifeDecisionForm : Form
    {
        public LifeDecisionForm()
        {
            InitializeComponent();
        }

        private bool IsEmpty(string input)
        {
            return string.IsNullOrWhiteSpace(input);
        }

        private bool IsNumeric(string input)
        {
            return double.TryParse(input, out _);
        }

        private string CheckAffordability(double budget, double cost)
        {
            double ratio = cost / budget;
            if (ratio <= 0.75) return "Affordable";
            if (ratio <= 1.0) return "Critical";
            return "Not Affordable";
        }

        private int ComputePriority(int importance, string urgency)
        {
            int urgencyWeight = 0;
            if (urgency == "Low") urgencyWeight = 1;
            else if (urgency == "Medium") urgencyWeight = 2;
            else if (urgency == "High") urgencyWeight = 3;
            return importance * urgencyWeight;
        }

        private string EvaluateRisk(string riskLevel)
        {
            if (riskLevel == "Low") return "Safe";
            if (riskLevel == "Medium") return "Moderate";
            return "High Risk";
        }

        private string GenerateDecision(string affordability, int priorityScore, string risk)
        {
            if (affordability == "Not Affordable" || risk == "High Risk")
                return "Not Recommended";
            if (affordability == "Affordable" && priorityScore >= 20 && risk == "Safe")
                return "Proceed Immediately";
            if (affordability == "Critical" || risk == "Moderate")
                return "Proceed with Caution";
            return "Delay Decision";
        }

        private string GenerateExplanation(string affordability, int priorityScore, string risk, string decision)
        {
            if (decision == "Proceed Immediately")
                return "Your budget covers the cost comfortably, the priority is high, and the risk is low. This is a good time to move forward.";
            if (decision == "Proceed with Caution")
                return "There are some financial or risk concerns. You can still proceed but plan carefully and monitor progress.";
            if (decision == "Delay Decision")
                return "The current conditions are not ideal. Consider waiting until your budget improves or the urgency increases.";
            return "The cost exceeds your budget or the risk is too high. It is not advisable to proceed at this time.";
        }

        private void DisplayResult(string affordability, int priorityScore, string risk, string decision, string explanation)
        {
            lblAffordabilityResult.Text = affordability;
            lblPriorityResult.Text = priorityScore.ToString();
            lblRiskResult.Text = risk;
            lblDecisionResult.Text = decision;
            lblExplanationResult.Text = explanation;

            if (decision == "Proceed Immediately")
                lblDecisionResult.ForeColor = Color.Green;
            else if (decision == "Proceed with Caution")
                lblDecisionResult.ForeColor = Color.DarkOrange;
            else
                lblDecisionResult.ForeColor = Color.Red;
        }

        private void ResetForm()
        {
            txtBudget.Clear();
            txtCost.Clear();
            cmbUrgency.SelectedIndex = -1;
            nudImportance.Value = 1;
            cmbRisk.SelectedIndex = -1;
            lblAffordabilityResult.Text = "-";
            lblPriorityResult.Text = "-";
            lblRiskResult.Text = "-";
            lblDecisionResult.Text = "-";
            lblDecisionResult.ForeColor = Color.Black;
            lblExplanationResult.Text = "-";
        }

        private bool ValidateInputs()
        {
            if (IsEmpty(txtBudget.Text) || IsEmpty(txtCost.Text))
            {
                MessageBox.Show("Budget and Estimated Cost cannot be empty.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (!IsNumeric(txtBudget.Text) || !IsNumeric(txtCost.Text))
            {
                MessageBox.Show("Budget and Estimated Cost must be numeric values.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbUrgency.SelectedIndex == -1)
            {
                MessageBox.Show("Please select an Urgency Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            if (cmbRisk.SelectedIndex == -1)
            {
                MessageBox.Show("Please select a Risk Level.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }
            return true;
        }

        private void btnEvaluate_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs()) return;

            double budget = double.Parse(txtBudget.Text);
            double cost = double.Parse(txtCost.Text);
            string urgency = cmbUrgency.SelectedItem.ToString();
            int importance = (int)nudImportance.Value;
            string riskLevel = cmbRisk.SelectedItem.ToString();

            string affordability = CheckAffordability(budget, cost);
            int priorityScore = ComputePriority(importance, urgency);
            string risk = EvaluateRisk(riskLevel);
            string decision = GenerateDecision(affordability, priorityScore, risk);
            string explanation = GenerateExplanation(affordability, priorityScore, risk, decision);

            DisplayResult(affordability, priorityScore, risk, decision, explanation);
        }

        private void btnReset_Click(object sender, EventArgs e)
        {
            ResetForm();
        }
    }
}