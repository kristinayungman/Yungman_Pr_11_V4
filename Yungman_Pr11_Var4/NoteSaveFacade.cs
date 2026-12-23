using System;
using System.Collections.Generic;
using System.Text;
using System.IO;

namespace Yungman_Pr11_Var4
{
    // Фасад скрывает сложность: создание процессора, проверку пути, запись в файл
    public class NoteSaveFacade
    {
        public void SaveNote(string rawText, bool removeSpaces, bool addDate, string filePath)
        {
            // 1. Создаем базовый процессор
            ITextProcessor processor = new BaseTextProcessor();

            // 2. Накладываем декораторы в зависимости от выбора пользователя
            if (removeSpaces)
            {
                processor = new RemoveSpacesDecorator(processor);
            }

            if (addDate)
            {
                processor = new AddDateDecorator(processor);
            }

            // 3. Выполняем обработку
            string finalText = processor.Process(rawText);

            // 4. Сохраняем в файл (с обработкой исключений)
            try
            {
                File.WriteAllText(filePath, finalText);
            }
            catch (Exception ex)
            {
                throw new Exception($"Ошибка записи файла: {ex.Message}");
            }
        }
    }
}
