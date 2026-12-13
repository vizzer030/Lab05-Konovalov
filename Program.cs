Console.Write("Введите количество очков: ");
int points = Convert.ToInt32(Console.ReadLine());

string result = points switch
{
    < 0 => "Ошибка",
    < 1000 => "Новичок",
    < 5000 => "Опытный",
    < 10000 => "Продвинутый",
    _ => "Мастер"
};

Console.WriteLine(result);