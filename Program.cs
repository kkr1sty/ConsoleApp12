using System;

public class Bidder
{
    public string Name { get; set; }

    // Обработчик события (реагирует на изменение цены)
    public void OnPriceChanged(string lotName, decimal newPrice, Bidder bidder)
    {
        if (bidder != this)   //проверка не равен ли участнрик самому себе чтобы оповестить всех кроме себя самого о своей же ставке
        {
            Console.WriteLine($"[{Name}]: Новая ставка на '{lotName}' - {newPrice} (от {bidder.Name}).");
        }
    }
}

public class AuctionLot
{
    public string lot_name = "Старинная ваза";
    public decimal firstprice = 1000;

    public delegate void PriceChanged(string lotName, decimal price, Bidder bidder);    // создаем делегат- это тип данных для ссылания на методы.Сигнатура делегата и метода на который он ссылаеться должна быть одинакова.

    
    public event PriceChanged PriseChange;  //event-это некая обертка для делегата.

    public void PlaceBid(Bidder bidder, decimal newPrice)
    {
        Console.WriteLine($"\n{bidder.Name} делает ставку: {newPrice}");

        if (newPrice > firstprice)
        {
            firstprice = newPrice;       //переписываем новую цену за старую
            PriseChange?.Invoke(lot_name, newPrice, bidder);   //знак ? проверяет если нулл програма не упадет с ошибкой,invoke-вызвать у всех подписчиков
        }
        else
        {
            Console.WriteLine($"Ставка не принята. Сумма должна быть выше {firstprice}.");  
        }
    }
}

class Program
{
    static void Main()
    {
        AuctionLot lot = new AuctionLot();
        Console.WriteLine($"--- Аукцион начинается! Лот: '{lot.lot_name}'. Начальная цена: {lot.firstprice} ---\n");

        Bidder ivan = new Bidder { Name = "Иван" };  //создаем участников 
        Bidder petr = new Bidder { Name = "Петр" };
        Bidder anna = new Bidder { Name = "Анна" };

        // Подписка участников на событие
        lot.PriseChange += ivan.OnPriceChanged;
        Console.WriteLine($"Участник '{ivan.Name}' подписался на лот.");

        lot.PriseChange += petr.OnPriceChanged;
        Console.WriteLine($"Участник '{petr.Name}' подписался на лот.");

        lot.PriseChange += anna.OnPriceChanged;
        Console.WriteLine($"Участник '{anna.Name}' подписался на лот.");

        // Имитация торгов
        lot.PlaceBid(ivan, 1200);
        lot.PlaceBid(anna, 1500);
        lot.PlaceBid(petr, 1300);
    }
}


//пришлость использовать ии потому что было  тяжело понять как реализовать делегат и event в примере аукциона даже после прослушивания темы про них.