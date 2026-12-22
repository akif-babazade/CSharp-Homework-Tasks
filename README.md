# C# Ev Tapşırıqları

Müəllimin verdiyi iki ev tapşırığı. Hər ikisi C# (.NET 10) konsol tətbiqidir və bir solution-da birləşdirilib: `CSharp-Homework-Tasks.slnx`.

| # | Layihə | Mövzu |
|---|--------|-------|
| 1 | [Task1-InterfaceStaticExtension](Task1-InterfaceStaticExtension) | Interface, abstract class, miras (inheritance), extension metod |
| 2 | [Task2-OnlineShopping](Task2-OnlineShopping) | Interface, constructor vasitəsilə asılılığın ötürülməsi, servis sinifləri |

## Tapşırıq 1 - Bank kartları (Interface + Static Extension)

Kartların idarə olunması üçün kiçik sistem.

- `Card` - abstract baza sinif: `Id`, `Balance`, `Bonus` və yoxlanılan `CardNumber` (düz 16 rəqəm).
- `DebitCard` - yalnız balansdakı pulu xərcləyə bilər.
- `CreditCard` - əvvəlcə balansı, sonra `Limit` hesabına xərcləyir.
- `ICardService` / `CardService` - kart əlavə etmə (eyni nömrəli kart əlavə olunmur) və nömrəyə görə axtarış.
- `CardExtensions.MaskCardNumber()` - extension metod, kart nömrəsini `1234********3456` formatında göstərir.

## Tapşırıq 2 - Onlayn mağaza

Məhsul və sifariş idarəetməsi.

- `Product` - `Id`, `Name`, `Price`, `StockCount`.
- `IProductService` / `ProductService` - məhsul əlavə etmə, siyahı, ID ilə axtarış və silmə.
- `IOrderService` / `OrderService` - sifariş yaratma (məhsulun olması, miqdarın müsbət olması və stokun kifayət etməsi yoxlanılır) və ümumi qiymətin hesablanması. `OrderService` `IProductService`-i constructor vasitəsilə alır.

## İşə salmaq

[.NET 10 SDK](https://dotnet.microsoft.com/download) lazımdır.

```bash
# Tapşırıq 1
dotnet run --project Task1-InterfaceStaticExtension

# Tapşırıq 2
dotnet run --project Task2-OnlineShopping
```

Visual Studio-da `CSharp-Homework-Tasks.slnx` faylını açın, istədiyiniz layihəyə sağ klikləyin, **Set as Startup Project** seçin və `F5` basın.

## Qovluq strukturu

```
CSharp-Homework-Tasks/
├── CSharp-Homework-Tasks.slnx
├── Task1-InterfaceStaticExtension/
└── Task2-OnlineShopping/
```
