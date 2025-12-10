using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace lab11._3
{
    public partial class Form1 : Form
    {
        // ------ ДЕЛЕГАТ -------
        public delegate void CameraHandler(string msg);

        CameraHandler photoHandlers;

        // Параметри карти пам’яті
        int memoryMax = 500;
        int memoryUsed = 0;

        Random rnd = new Random();

        public Form1()
        {
            InitializeComponent();

            // Підписка делегатів
            photoHandlers += OnPhotoMade_Log;
            photoHandlers += OnPhotoMade_UpdateMemory;
        }

        // ЛОГ у label1
        public void OnPhotoMade_Log(string msg)
        {
            label1.Text += msg + "\n";
        }

        // ОНОВЛЕННЯ ПАМ’ЯТІ у label2
        public void OnPhotoMade_UpdateMemory(string msg)
        {
            label2.Text = $"Заповнення карти: {memoryUsed} / {memoryMax}";
        }

        // ============================
        //   МЕТОД ЗРОБИТИ ФОТО (1–4)
        // ============================
        public void TakePhotos()
        {
            if (memoryUsed >= memoryMax)
            {
                photoHandlers?.Invoke("⚠ Карта пам’яті повністю заповнена!");
                return;
            }

            // випадкова кількість фото від 1 до 4
            int count = rnd.Next(1, 5);

            // випадково обираємо тип фото
            bool simple = rnd.Next(0, 2) == 0;

            int memoryPerPhoto = simple ? 10 : 35;
            int totalMemory = memoryPerPhoto * count;

            // перевірка на переповнення карти
            if (memoryUsed + totalMemory > memoryMax)
            {
                photoHandlers?.Invoke("⚠ Недостатньо місця для цих фото!");
                return;
            }

            // додаємо зайняту пам’ять
            memoryUsed += totalMemory;

            // формуємо текст
            string line = simple
                ? $"{count} - прості займають {totalMemory} пам’яті."
                : $"{count} - складні займають {totalMemory} пам’яті.";

            // викликаємо делегати
            photoHandlers?.Invoke(line);
        }

        // НАТИСКАННЯ КНОПКИ
        private void button1_Click(object sender, EventArgs e)
        {
            TakePhotos();
        }
    }
}