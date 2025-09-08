namespace LearnEFCoreProj.BLL.Interfaces;

public interface IUnitOfWork
{
    Task SaveChangesAsync();
}