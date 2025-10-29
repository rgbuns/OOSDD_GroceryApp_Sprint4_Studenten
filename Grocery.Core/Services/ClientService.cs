using Grocery.Core.Interfaces.Repositories;
using Grocery.Core.Interfaces.Services;
using Grocery.Core.Models;
using System.Collections.Generic;
using System.Linq;

namespace Grocery.Core.Services
{
    public class ClientService : IClientService
    {
        private readonly IClientRepository _clientRepository;
        private Client _currentClient;

        public ClientService(IClientRepository clientRepository)
        {
            _clientRepository = clientRepository;
        }

        public Client? Get(string email)
        {
            return _clientRepository.Get(email);
        }

        public Client? Get(int id)
        {
            return _clientRepository.Get(id);
        }

        public List<Client> GetAll()
        {
            return _clientRepository.GetAll();
        }
        
        public Client GetCurrentClient()
        {
            if (_currentClient == null)
            {

                _currentClient = _clientRepository.GetAll().First();
            }

            return _currentClient;
        }

        public void SetCurrentClient(Client client)
        {
            _currentClient = client;
        }
    }
}

