using System;
using System.Windows.Forms;

namespace MortgageCalculator
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
        }

        private void btnCalculate_Click(object sender, EventArgs e)
        {
            try
            {
                [cite_start]
                double totalPrice = double.Parse(txtTotalPrice.Text);
                double downPayment = double.Parse(txtDownPayment.Text); 
                double annualRate = double.Parse(txtRate.Text) / 100;
                int years = (int)numYears.Value;
                int graceYears = (int)numGrace.Value;

                [cite_start]
                double loanAmount = totalPrice - downPayment;
                double monthlyRate = annualRate / 12;
                int totalMonths = years * 12;
                int graceMonths = graceYears * 12;
                int amortizeMonths = totalMonths - graceMonths;

                double monthlyPayment = 0;
                if (amortizeMonths > 0)
                {
                    [cite_start]
                    monthlyPayment = loanAmount * (Math.Pow(1 + monthlyRate, amortizeMonths) * monthlyRate) 
                                     / (Math.Pow(1 + monthlyRate, amortizeMonths) - 1);
                }

                [cite_start]
                double firstMonthInterest = loanAmount * monthlyRate;
                double firstMonthPrincipal = (graceMonths > 0) ? 0 : monthlyPayment - firstMonthInterest;
                double totalInterest = (firstMonthInterest * graceMonths) + (monthlyPayment * amortizeMonths) - loanAmount;
                double totalRepayment = loanAmount + totalInterest;

                [cite_start]
                lblLoanAmount.Text = loanAmount.ToString("N2");
                lblMonthlyPay.Text = (graceMonths > 0 ? $"寬限期內: {(firstMonthInterest):N2}, 之後: {monthlyPayment:N2}" : monthlyPayment.ToString("N2"));
                lblFirstInterest.Text = firstMonthInterest.ToString("N2");
                lblFirstPrincipal.Text = firstMonthPrincipal.ToString("N2");
                lblTotalInterest.Text = totalInterest.ToString("N2");
                lblTotalPay.Text = totalRepayment.ToString("N2");
            }
            catch (Exception)
            {
                [cite_start]MessageBox.Show("請輸入正確的數字格式！", "輸入錯誤", MessageBoxButtons.OK, MessageBoxIcon.Error); [cite: 34]
            }
        }
    }
}
