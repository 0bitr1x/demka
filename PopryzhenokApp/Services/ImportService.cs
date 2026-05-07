using System.Globalization;
using PopryzhenokApp.Data;
using PopryzhenokApp.Models;

namespace PopryzhenokApp.Services;

public class ImportService
{
    private readonly PopryzhenokDbContext _context;

    public ImportService(PopryzhenokDbContext context)
    {
        _context = context;
    }

    public void ImportAgents(string filePath)
    {
        var lines = File.ReadAllLines(filePath).Skip(1);
        foreach (var line in lines)
        {
            var parts = line.Split(';');
            if (parts.Length < 10) continue;

            var typeName = parts[0];
            var type = _context.AgentTypes.FirstOrDefault(t => t.Title == typeName);
            if (type == null)
            {
                type = new AgentType { Title = typeName };
                _context.AgentTypes.Add(type);
                _context.SaveChanges();
            }

            var email = parts[2].Replace("email: ", "");
            var phone = parts[3].Replace("phone: ", "");
            
            var priorityStr = parts[6].Replace("Приоритет = ", "").Replace(" в приоритете на поставку", "");
            int.TryParse(priorityStr, out int priority);

            var agent = new Agent
            {
                AgentTypeID = type.ID,
                Title = parts[1],
                Email = email,
                Phone = phone,
                Logo = parts[4].TrimStart('\\'),
                Address = parts[5],
                Priority = priority,
                DirectorName = parts[7],
                INN = parts[8],
                KPP = parts[9]
            };

            _context.Agents.Add(agent);
        }
        _context.SaveChanges();
    }
}
