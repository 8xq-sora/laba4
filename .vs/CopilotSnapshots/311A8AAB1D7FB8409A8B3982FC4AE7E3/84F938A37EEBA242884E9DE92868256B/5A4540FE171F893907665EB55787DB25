using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Core;

namespace Shared
{
    
        public interface IJerboaView
        {

            event Action<int> JerboaSelected;
            event Action<int> PetJerboa;
            event Action<int> FeedJerboa;

            event Action AddJerboa;
            event Action<int> RemoveJerboa;

            event Action RefreshJerboaRe;
            //event Action<int> SelectedItemChanged;

            // New event: request to show diagram for a specific Jerboa
            event Action<int> JerboaDiagramRequested;

            //void ShowJerboas(IEnumerable<Jerboa> jerboas);
            //void ShowMessage(string message);
            //Jerboa GetJerboa();
            //void UpdateJerboas(IEnumerable<Jerboa> jerboas);


             // Методы для Presenter
            void DisplayJerboas(List<Jerboa> jerboas);
            void DisplayMessage(string message);
            //void ClearSelection();

            // Метод для отображения диаграммы выбранного тушканчика
            void ShowDiagram(int jerboaId);

            // Методы для получения данных от пользователя
            (string name, int colorId) GetNewJerboaData();
            //int GetSelectedJerboaId();
            //bool ConfirmAction(string message);
            void SetAvailableColors(List<JerboaColor> colors);


    }


        public interface IJerboaService
        {
            
            List<Jerboa> GetAllJerboas();
            List<JerboaColor> GetAllColors();
            Jerboa GetJerboaById(int id);
            Jerboa AddJerboa(string name, int colorId);
            //bool UpdateJerboa(Jerboa jerboa);
            bool RemoveJerboa(int id);
            bool PetJerboa(int id);
            bool FeedJerboa(int id);

         }

        public interface IRepository<T> where T : IDomainObject
        {
            void Add(T entity);
            bool Delete(int id);
            IEnumerable<T> ReadAll();
            T ReadById(int id);
            void Update(T entity);
        }
    

}
