using InterfaceStaticExtension;
Console.OutputEncoding = System.Text.Encoding.UTF8;

ICardService cardService = new CardService();

DebitCard debitCard = new DebitCard
{
    Id = 1,
    CardNumber = "1234567890123456",
    Balance = 1000,
    Bonus = 50
};

CreditCard creditCard = new CreditCard
{
    Id = 2,
    CardNumber = "9876543210987654",
    Balance = 500,
    Bonus = 20,
    Limit = 1000
};

cardService.AddCard(debitCard);
cardService.AddCard(creditCard);
cardService.AddCard(debitCard); // Attempt to add the same debit card again

Card? searchCard = cardService.GetCardByNumber("1234567890123456");

if (searchCard != null)
{
    Console.WriteLine($"Card found: {searchCard}");
}
else
{
    Console.WriteLine("Card not found.");
}

Console.WriteLine($"Debit 30: {debitCard.Withdraw(30)}, balance: {debitCard.Balance}");
Console.WriteLine($"Debit 500: {debitCard.Withdraw(500)}, balance: {debitCard.Balance}");
Console.WriteLine($"Credit 120: {creditCard.Withdraw(120)}, balance: {creditCard.Balance}, limit: {creditCard.Limit}");
Console.WriteLine($"Credit 1000: {creditCard.Withdraw(1000)}, balance: {creditCard.Balance}, limit: {creditCard.Limit}");

Console.WriteLine(debitCard.MaskCardNumber());

try
{
    debitCard.CardNumber = "1234"; // Invalid card number
}
catch (ArgumentException ex)
{
    Console.WriteLine($"Error: {ex.Message}");
}
