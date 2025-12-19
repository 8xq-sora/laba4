using System;
using System.Windows.Forms;
using DataAccessLayer;
using Core;
using Shared;
using Presenter;
using BusinessLogic;

namespace WinFormsApp
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            try
            {
                ApplicationConfiguration.Initialize();

                // 1. СОЗДАЕМ РЕПОЗИТОРИИ (Data Access Layer)
                IRepository<Jerboa> jerboaRepository = new EntityRepository<Jerboa>();
                IRepository<JerboaColor> colorRepository = new EntityRepository<JerboaColor>();

                // 2. СОЗДАЕМ СЕРВИС БИЗНЕС-ЛОГИКИ (Business Logic)
                IJerboaService jerboaService = new JerboaService(jerboaRepository, colorRepository);

                // 3. СОЗДАЕМ VIEW (WinForms Form)
                MainForm mainView = new MainForm();

                // 4. СОЗДАЕМ PRESENTER и связываем все компоненты
                Presenterr presenter = new Presenterr(mainView, jerboaService);

                // 5. ЗАПУСКАЕМ ПРИЛОЖЕНИЕ
                Application.Run(mainView);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    $"Критическая ошибка при запуске приложения:\n\n{ex.Message}\n\n" +
                    $"Stack Trace:\n{ex.StackTrace}",
                    "Ошибка запуска",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error
                );
            }
        }
    }
}
