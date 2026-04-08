using SV22T1020620.DataLayers.Interfaces;
using SV22T1020620.Models.Partner;

public class CustomerService
{
    private readonly ICustomerRepository _repo;

    public CustomerService(ICustomerRepository repo)
    {
        _repo = repo;
    }

    public int Register(Customer data)
    {
        var exist = _repo.GetByEmail(data.Email);
        if (exist != null)
            return 0;

        return _repo.Add(data);
    }

    public Customer? Authorize(string email, string password)
    {
        return _repo.Authorize(email, password);
    }

    public Customer? GetById(int id)
    {
        return _repo.GetById(id);
    }

    public int Update(Customer data)
    {
        return _repo.Update(data);
    }

    public int ChangePassword(int id, string newPass)
    {
        return _repo.ChangePassword(id, newPass);
    }
}