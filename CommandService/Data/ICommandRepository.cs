namespace CommandService.Data;
using CommandService.Models;  
public interface ICommandRepository
{
    bool SaveChanges();

    IEnumerable<Command> GetAllCommands();
    IEnumerable<Command> GetAllCommandsForPlatform(int platformId);
    Command? GetCommand(int commandId);
    void CreateCommand(Command command);
}