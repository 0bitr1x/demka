using Microsoft.EntityFrameworkCore;
using PopryzhenokApp.Controls;
using PopryzhenokApp.Data;
using PopryzhenokApp.Models;

namespace PopryzhenokApp;

public partial class MainForm : Form
{
    private readonly PopryzhenokDbContext _context;
    private List<Agent> _allAgents = new();
    private List<Agent> _filteredAgents = new();
    private int _currentPage = 1;
    private const int ItemsPerPage = 10;

    public MainForm(PopryzhenokDbContext context)
    {
        _context = context;
        InitializeComponent();
        LoadInitialData();
    }

    private void LoadInitialData()
    {
        _allAgents = _context.Agents
            .Include(a => a.AgentType)
            .Include(a => a.ProductSales)
            .ThenInclude(ps => ps.Product)
            .ToList();

        var types = _context.AgentTypes.ToList();
        cmbFilter.Items.Add("Все типы");
        foreach (var type in types)
        {
            cmbFilter.Items.Add(type.Title);
        }
        cmbFilter.SelectedIndex = 0;

        cmbSort.Items.AddRange(new string[] { "Наименование (возр.)", "Наименование (убыв.)", "Скидка (возр.)", "Скидка (убыв.)", "Приоритет (возр.)", "Приоритет (убыв.)" });
        cmbSort.SelectedIndex = 0;

        ApplyFilters();
    }

    private void ApplyFilters()
    {
        string searchText = txtSearch.Text.ToLower();
        string selectedType = cmbFilter.SelectedItem?.ToString() ?? "Все типы";

        _filteredAgents = _allAgents.Where(a => 
            (string.IsNullOrEmpty(searchText) || 
             a.Title.ToLower().Contains(searchText) || 
             a.Email?.ToLower().Contains(searchText) == true || 
             a.Phone.ToLower().Contains(searchText)) &&
            (selectedType == "Все типы" || a.AgentType.Title == selectedType)
        ).ToList();

        ApplySorting();
    }

    private void ApplySorting()
    {
        switch (cmbSort.SelectedIndex)
        {
            case 0: _filteredAgents = _filteredAgents.OrderBy(a => a.Title).ToList(); break;
            case 1: _filteredAgents = _filteredAgents.OrderByDescending(a => a.Title).ToList(); break;
            case 2: _filteredAgents = _filteredAgents.OrderBy(a => CalculateDiscount(a)).ToList(); break;
            case 3: _filteredAgents = _filteredAgents.OrderByDescending(a => CalculateDiscount(a)).ToList(); break;
            case 4: _filteredAgents = _filteredAgents.OrderBy(a => a.Priority).ToList(); break;
            case 5: _filteredAgents = _filteredAgents.OrderByDescending(a => a.Priority).ToList(); break;
        }

        _currentPage = 1;
        DisplayAgents();
    }

    private int CalculateDiscount(Agent agent)
    {
        decimal totalSalesAmount = agent.ProductSales.Sum(s => (decimal)s.ProductCount * s.Product.MinCostForAgent);
        if (totalSalesAmount < 10000) return 0;
        if (totalSalesAmount < 50000) return 5;
        if (totalSalesAmount < 150000) return 10;
        if (totalSalesAmount < 500000) return 20;
        return 25;
    }

    private void DisplayAgents()
    {
        flpAgents.Controls.Clear();
        var agentsToDisplay = _filteredAgents.Skip((_currentPage - 1) * ItemsPerPage).Take(ItemsPerPage);

        foreach (var agent in agentsToDisplay)
        {
            var control = new AgentControl(agent);
            control.Click += (s, e) => OpenEditForm(agent);
            foreach (Control child in control.Controls) child.Click += (s, e) => OpenEditForm(agent);
            flpAgents.Controls.Add(control);
        }

        UpdatePagination();
    }

    private void UpdatePagination()
    {
        pnlPagination.Controls.Clear();
        int pageCount = (int)Math.Ceiling((double)_filteredAgents.Count / ItemsPerPage);

        for (int i = 1; i <= pageCount; i++)
        {
            var btn = new Button { Text = i.ToString(), Width = 30, Tag = i };
            if (i == _currentPage) btn.Font = new Font(btn.Font, FontStyle.Bold | FontStyle.Underline);
            btn.Click += (s, e) => { _currentPage = (int)((Button)s).Tag; DisplayAgents(); };
            pnlPagination.Controls.Add(btn);
        }
    }

    private void OpenEditForm(Agent? agent)
    {
        // Module 4 task: Open edit form
        var form = new AgentEditForm(_context, agent);
        if (form.ShowDialog() == DialogResult.OK)
        {
            LoadInitialData();
        }
    }

    private void txtSearch_TextChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbFilter_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void cmbSort_SelectedIndexChanged(object sender, EventArgs e) => ApplyFilters();
    private void btnAddAgent_Click(object sender, EventArgs e) => OpenEditForm(null);
}
