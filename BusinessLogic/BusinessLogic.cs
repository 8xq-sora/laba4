using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using DataAccessLayer;
using Dapper;
using Ninject.Modules;
using Core;
using Shared;

namespace BusinessLogic
{
    
    public class JerboaService : IJerboaService
    {
        private readonly IRepository<Jerboa> _repository;
        private readonly IRepository<JerboaColor> _colorRepository;

        public JerboaService(IRepository<Jerboa> repository, IRepository<JerboaColor> colorRepository)
        {
            _repository = repository;
            _colorRepository = colorRepository;
        }

        //public class SimpleConfigModule : NinjectModule
        //{
        //    public override void Load()
        //    {
        //        Bind<IRepository<Jerboa>>().To<EntityRepository<Jerboa>>().InSingletonScope();
        //        Bind<IRepository<JerboaColor>>().To<EntityRepository<JerboaColor>>().InSingletonScope();

        //        Bind<JerboaService>().ToSelf().InSingletonScope();
        //    }
        //}


        //public List<JerboaColor> GetAllColors()
        //{
        //    return _colorRepository.GetAll() as List<JerboaColor>;
        //}

        public Jerboa AddJerboa(string name, int colorId)
        {
            var jerboa = new Jerboa
            {
                Name = name,
                JerboaColorId = colorId,
                countOfTouches = 0,
                countOfFeedings = 0,
            };
            _repository.Add(jerboa);
            return jerboa;
        }
        
        public void UpdateJerboa()
        {

        }

        public List<JerboaColor> GetAllColors()
        {
            return _colorRepository.ReadAll().ToList();
        }

        public List<Jerboa> GetAllJerboas()
        {
            return _repository.ReadAll().ToList();
        }
        public Jerboa GetJerboaById(int id)
        {
            return _repository.ReadById(id);
        }

        public bool RemoveJerboa(int id)
        {
            return _repository.Delete(id);
        }

        public bool PetJerboa(int id)
        {
            var jerboa = _repository.ReadById(id);
            if (jerboa != null)
            {
                jerboa.countOfTouches++;
                _repository.Update(jerboa);
                return true;
            }
            return false;
        }

        public bool FeedJerboa(int id)
        {
            var jerboa = _repository.ReadById(id);
            if (jerboa != null)
            {
                jerboa.countOfFeedings++;
                _repository.Update(jerboa);
                return true;
            }
            return false;
        }

    }
}
