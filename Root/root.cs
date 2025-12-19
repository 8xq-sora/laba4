//// Убедитесь, что все using есть:
//using System;
////using System.Windows.Forms;
////using BusinessLogic.Services;    // если JerboaService там
////using DataAccessLayer;           // если EntityRepository там  
////using Core;                      // если Jerboa, JerboaColor там
////using Shared.Interfaces;         // если IJerboaService, IRepository там
////using Presenter;                 // если JerboaPresenter там
////using WinFormsApp;               // если MainForm там


//namespace CompositionRoot
//{
//    internal static class Program
//    {
//        [STAThread]
//        static void Main()
//        {
//            // Инициализация приложения
//            //InitializeApplication();
//        }

//        //private static void InitializeApplication()
//        //{
//        //    try
//        //    {
//        //        Application.EnableVisualStyles();
//        //        Application.SetCompatibleTextRenderingDefault(false);

//        //        // 1. ИНИЦИАЛИЗАЦИЯ РЕПОЗИТОРИЕВ
//        //        IRepository<Jerboa> jerboaRepository = new EntityRepository<Jerboa>();
//        //        IRepository<JerboaColor> colorRepository = new EntityRepository<JerboaColor>();

//        //        // 2. СОЗДАНИЕ СЕРВИСА БИЗНЕС-ЛОГИКИ
//        //        IJerboaService jerboaService = new JerboaService(
//        //            jerboaRepository,
//        //            colorRepository
//        //        );

//        //        // 3. СОЗДАНИЕ VIEW
//        //        MainForm mainView = new MainForm();

//        //        // 4. СОЗДАНИЕ И ИНИЦИАЛИЗАЦИЯ PRESENTER
//        //        JerboaPresenter presenter = new JerboaPresenter(mainView, jerboaService);

//        //        // 5. ЗАПУСК ПРИЛОЖЕНИЯ
//        //        Application.Run(mainView);
//        //    }
//        //    catch (Exception ex)
//        //    {
//        //        MessageBox.Show(
//        //            $"Ошибка запуска приложения: {ex.Message}\n\n" +
//        //            $"Stack Trace: {ex.StackTrace}",
//        //            "Критическая ошибка",
//        //            MessageBoxButtons.OK,
//        //            MessageBoxIcon.Error
//        //        );

//        //        Environment.Exit(1);
//        //    }
//    }
//    //}
//}