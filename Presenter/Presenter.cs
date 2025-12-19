using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Shared;
using Core;

namespace Presenter
{
    public class Presenterr
    {
        private readonly IJerboaView _view;
        private readonly IJerboaService _service;

        public Presenterr(IJerboaView view, IJerboaService service)
        {
            _view = view;
            _service = service;
            LoadAvailableColors();

            
            _view.AddJerboa += Add;
            _view.RemoveJerboa += Remove;
            _view.PetJerboa += Pet;
            _view.FeedJerboa += Feed;
            _view.RefreshJerboaRe += RefreshJerboas;
            // subscribe to diagram request
            _view.JerboaDiagramRequested += ShowDiagram;
            
        }
        private void LoadAvailableColors()
        {
            try
            {
                var colors = _service.GetAllColors();
                _view.SetAvailableColors(colors);
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"Ошибка загрузки цветов: {ex.Message}");
            }
        }
        private void RefreshJerboas()
        {
            LoadJerboas();
        }

        private void Pet(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _view.DisplayMessage("тушканчик не выбран для поглаживания!");
                    return;
                }

                bool success = _service.PetJerboa(id);
                if (success)
                {
                    _view.DisplayMessage($"Тушканчик {id} поглажен! (^-^)");
                    LoadJerboas();
                }
                else
                {
                    _view.DisplayMessage($"Не удалось погладить тушканчика {id} (т-т)");
                }
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"ошибка.. {ex.Message}");
            }
        }

        private void Feed(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _view.DisplayMessage("тушканчик не выбран для кормления!");
                    return;
                }

                bool success = _service.FeedJerboa(id);

                if (success)
                {
                    _view.DisplayMessage($"Тушканчик {id} покормлен! (^-^)");
                    LoadJerboas();
                }
                else
                {
                    _view.DisplayMessage($"Не удалось покормить тушканчика {id} (т-т)");
                }
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"ошибка.. {ex.Message}");
            }
        }

        private void Remove(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _view.DisplayMessage("тушканчик не выбран для удаления!");
                    return;
                }

                //bool confirm = _view.ConfirmAction(
                //    $"Вы уверены, что хотите удалить тушканчика {id}?"
                //);

                //if (!confirm) return;

                bool success = _service.RemoveJerboa(id);

                if (success)
                {
                    _view.DisplayMessage("Тушканчик удалён.... (T0T)");
                    LoadJerboas();
                    //_view.ClearSelection();
                }
                else
                {
                    _view.DisplayMessage($"тушканчика {id} удалить не удалось");
                }
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"ошибка.. {ex.Message}");
            }
        }

        private void Add()
        {

            try
            {
                var (name, colorId) = _view.GetNewJerboaData();

                if (string.IsNullOrWhiteSpace(name))
                {
                    _view.DisplayMessage("Имя тушканчика не может быть пустым!");
                    return;
                }

                if (colorId <= 0)
                {
                    _view.DisplayMessage("Не выбран цвет тушканчика!");
                    return;
                }

                Jerboa success = _service.AddJerboa(name, colorId);

                if (success != null)
                {
                    _view.DisplayMessage($"Тушканчик {name} добавлен! (^-^)");
                    LoadJerboas();
                    //_view.ClearSelection();
                }
                else
                {
                    _view.DisplayMessage("добавить тушканчика не удалось");
                }
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"ошибка.. {ex.Message}");
            }
        }

        private void LoadJerboas()
        {
            try
            {
                var jerboas = _service.GetAllJerboas();
                _view.DisplayJerboas(jerboas);
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"ошибка.. :{ex.Message}");
            }
        }

        private void ShowDiagram(int id)
        {
            try
            {
                if (id <= 0)
                {
                    _view.DisplayMessage("тушканчик не выбран для диаграммы!");
                    return;
                }

                // Optionally verify the jerboa exists via service
                var jerboa = _service.GetJerboaById(id);
                if (jerboa == null)
                {
                    _view.DisplayMessage($"Тушканчик с ID {id} не найден.");
                    return;
                }

                _view.ShowDiagram(id);
            }
            catch (Exception ex)
            {
                _view.DisplayMessage($"ошибка.. {ex.Message}");
            }
        }
    }
}
