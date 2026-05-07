using PopryzhenokApp.Models;

namespace PopryzhenokApp.Controls;

public partial class AgentControl : UserControl
{
    private Agent _agent;

    public AgentControl(Agent agent)
    {
        _agent = agent;
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        lblTitle.Text = $"{_agent.AgentType.Title} | {_agent.Title}";
        lblSales.Text = $"{GetSalesCount()} продаж за год";
        lblPhone.Text = _agent.Phone;
        lblPriority.Text = $"Приоритетность: {_agent.Priority}";
        lblDiscount.Text = $"{CalculateDiscount()}%";

        if (!string.IsNullOrEmpty(_agent.Logo))
        {
            try 
            {
                picLogo.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Resources", _agent.Logo));
            }
            catch
            {
                picLogo.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "picture.png"));
            }
        }
        else
        {
            picLogo.Image = Image.FromFile(Path.Combine(Application.StartupPath, "Resources", "picture.png"));
        }

        if (CalculateDiscount() >= 25)
        {
            this.BackColor = ColorTranslator.FromHtml("#F9969E"); // Additional background for high discount? No, style guide says #F9969E is additional background.
            // "Агенты со скидкой 25% и выше должны быть выделены светло-зеленым цветом."
            this.BackColor = Color.LightGreen;
        }
    }

    private int GetSalesCount()
    {
        var yearAgo = DateTime.Now.AddDays(-365);
        return _agent.ProductSales.Where(s => s.SaleDate >= yearAgo).Sum(s => s.ProductCount);
    }

    private int CalculateDiscount()
    {
        decimal totalSalesAmount = _agent.ProductSales.Sum(s => (decimal)s.ProductCount * s.Product.MinCostForAgent);
        
        if (totalSalesAmount < 10000) return 0;
        if (totalSalesAmount < 50000) return 5;
        if (totalSalesAmount < 150000) return 10;
        if (totalSalesAmount < 500000) return 20;
        return 25;
    }
}
