using System;
using System.Collections.Generic;
using System.Text;

namespace Yungman_Pr11_Var4
{
    // 1. Общий интерфейс
    public interface ITextProcessor
    {
        string Process(string text);
    }

    // 2. Базовый компонент (просто возвращает текст как есть)
    public class BaseTextProcessor : ITextProcessor
    {
        public string Process(string text)
        {
            return text;
        }
    }

    // 3. Базовый декоратор
    public abstract class TextDecorator : ITextProcessor
    {
        protected ITextProcessor _processor;

        public TextDecorator(ITextProcessor processor)
        {
            _processor = processor;
        }

        public virtual string Process(string text)
        {
            return _processor.Process(text);
        }
    }

    // 4. Конкретный декоратор: Удаление лишних пробелов
    public class RemoveSpacesDecorator : TextDecorator
    {
        public RemoveSpacesDecorator(ITextProcessor processor) : base(processor) { }

        public override string Process(string text)
        {
            // Сначала получаем результат от предыдущего шага
            string result = base.Process(text);

            // Удаляем повторяющиеся пробелы (регулярное выражение или простая замена)
            // Здесь простой вариант: заменяем 2+ пробела на 1
            while (result.Contains("  "))
            {
                result = result.Replace("  ", " ");
            }
            return result.Trim(); // Убираем пробелы в начале и конце
        }
    }

    // 5. Конкретный декоратор: Добавление даты
    public class AddDateDecorator : TextDecorator
    {
        public AddDateDecorator(ITextProcessor processor) : base(processor) { }

        public override string Process(string text)
        {
            string result = base.Process(text);
            return result + Environment.NewLine + Environment.NewLine +
                   $"--- Сформировано: {DateTime.Now.ToShortDateString()} {DateTime.Now.ToShortTimeString()} ---";
        }
    }
}
