namespace CommandService.Data;
using CommandService.Models;

public class CommandRepository : ICommandRepository
{
    private readonly AppDbContext _context;

    public CommandRepository(AppDbContext context)
    {
        _context = context;
    }

    public void CreateCommand(Command command)
    {
        if (command == null)
        {
            throw new ArgumentNullException(nameof(command));
        }

        _context.Commands.Add(command);
    }

    public IEnumerable<Command> GetAllCommands()
    {
        return _context.Commands.ToList();
    }

    public IEnumerable<Command> GetAllCommandsForPlatform(int platformId)
    {
        return _context.Commands
            .Where(c => c.PlatformId == platformId)
            .ToList();
    }

    public Command? GetCommand(int commandId)
    {
        return _context.Commands
            .FirstOrDefault(c => c.Id == commandId);
    }

    public bool SaveChanges()
    {
        return (_context.SaveChanges() >= 0);
    }
}