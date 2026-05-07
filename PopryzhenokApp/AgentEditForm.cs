using PopryzhenokApp.Data;
using PopryzhenokApp.Models;
using Microsoft.EntityFrameworkCore;

namespace PopryzhenokApp;

public partial class AgentEditForm : Form
{
    private readonly PopryzhenokDbContext _context;
    private Agent? _agent;

    public AgentEditForm(PopryzhenokDbContext context, Agent? agent)
    {
        _context = context;
        _agent = agent;
        InitializeComponent();
        LoadData();
    }

    private void LoadData()
    {
        cmbType.DataSource = _context.AgentTypes.ToList();
        cmbType.DisplayMember = "Title";
        cmbType.ValueMember = "ID";

        if (_agent != null)
        {
            txtTitle.Text = _agent.Title;
            cmbType.SelectedValue = _agent.AgentTypeID;
            numPriority.Value = _agent.Priority;
            txtAddress.Text = _agent.Address;
            txtINN.Text = _agent.INN;
            txtKPP.Text = _agent.KPP;
            txtDirector.Text = _agent.DirectorName;
            txtPhone.Text = _agent.Phone;
            txtEmail.Text = _agent.Email;
            
            LoadHistory();
            btnDelete.Visible = true;
        }
        else
        {
            _agent = new Agent();
            btnDelete.Visible = false;
        }
    }

    private void LoadHistory()
    {
        dgvHistory.DataSource = _context.ProductSales
            .Where(ps => ps.AgentID == _agent!.ID)
            .Include(ps => ps.Product)
            .Select(ps => new { ps.ID, Product = ps.Product.Title, ps.SaleDate, ps.ProductCount })
            .ToList();
    }

    private void btnSave_Click(object sender, EventArgs e)
    {
        if (string.IsNullOrWhiteSpace(txtTitle.Text) || string.IsNullOrWhiteSpace(txtINN.Text) || string.IsNullOrWhiteSpace(txtPhone.Text))
        {
            MessageBox.Show("Заполните обязательные поля (Наименование, ИНН, Телефон)", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
            return;
        }

        _agent!.Title = txtTitle.Text;
        _agent.AgentTypeID = (int)cmbType.SelectedValue;
        _agent.Priority = (int)numPriority.Value;
        _agent.Address = txtAddress.Text;
        _agent.INN = txtINN.Text;
        _agent.KPP = txtKPP.Text;
        _agent.DirectorName = txtDirector.Text;
        _agent.Phone = txtPhone.Text;
        _agent.Email = txtEmail.Text;

        if (_agent.ID == 0)
        {
            _context.Agents.Add(_agent);
        }

        try
        {
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Ошибка при сохранении: {ex.Message}", "Ошибка", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }

    private void btnDelete_Click(object sender, EventArgs e)
    {
        if (_agent!.ProductSales.Any())
        {
            MessageBox.Show("Удаление запрещено, так как у агента есть информация о реализации продукции.", "Предупреждение", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (MessageBox.Show("Вы уверены, что хотите удалить этого агента?", "Подтверждение", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
        {
            _context.Agents.Remove(_agent);
            _context.SaveChanges();
            DialogResult = DialogResult.OK;
        }
    }
}
