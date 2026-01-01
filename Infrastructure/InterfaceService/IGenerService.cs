public interface IGenerService
{
     void AddGener(Gener gener);
    string UpdateGener(int generid, string Name);
    string DeleteGener(int generid);
     List<Gener> GetGener();
     Gener GetGenerById(int generid);
}