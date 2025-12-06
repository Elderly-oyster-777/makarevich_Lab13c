using System;
using System.Collections.Generic;
using System.Windows;
using System.Windows.Media;

namespace Цитата_Великого
{
    public partial class MainWindow : Window
    {
        private List<string> quotes = new List<string>
        {
            "Когда Стегхем говорит «Hello World», мир отвечает «Простите, сэр».",
            "Жи-ши пиши от души.",
            "Есть два типа программистов: те, кто пишет код, и боги.",
            "Если оно работает — не трогай. Если не работает — тем более не трогай.",
            "Как говорил мой дед, «Я твой дед».",
            "Ошибка — это не проблема. Проблема — это когда ты не знаешь, где искать ошибку.",
            "Лучше один раз увидеть, чем сто раз отладить.",
            "Безопасность — это процесс, а не результат.",
            "Если заблудился в лесу, иди домой.",
            "В жизни всегда есть две дороги: одна — первая, а другая — вторая.",
            "Никогда не сдавайтесь, идите к своей цели! А если будет сложно – сдавайтесь.",
            "Запомни: всего одна ошибка – и ты ошибся."
        };

        private Random random = new Random();
        private List<Brush> colors = new List<Brush>
        {
            Brushes.LightBlue,
            Brushes.LightGreen,
            Brushes.LightCoral,
            Brushes.LightGoldenrodYellow,
            Brushes.LightPink
        };

        public MainWindow()
        {
            InitializeComponent();
            ShowRandomQuote();
        }

        private void NewQuoteButton_Click(object sender, RoutedEventArgs e)
        {
            ShowRandomQuote();
        }

        private void ShowRandomQuote()
        {
            if (quotes.Count == 0) return;

            int quoteIndex = random.Next(quotes.Count);
            int colorIndex = random.Next(colors.Count);

            QuoteTextBlock.Text = quotes[quoteIndex];
            QuoteTextBlock.Foreground = colors[colorIndex];
        }
    }
}