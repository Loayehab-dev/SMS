namespace ConsoleApp2;
public interface IRepository<T>
{
    void AddMember(T member);
    public void GetAll();
    void GetById(int id);
    void Search(string criteria);
    void SaveToFile(string filePath);
    void LoadFromFile(string filePath);


}