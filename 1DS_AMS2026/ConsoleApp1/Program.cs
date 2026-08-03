// See https://aka.ms/new-console-template for more information
int num, total;  // inteiro num, total
Console.WriteLine("O dobro de um número!");  // Escreva("O dobro de um número!")
Console.WriteLine("");
num = int.Parse(Console.ReadLine()); // Leia(num)
Console.ReadLine();
total = num * 2;
Console.WriteLine("O número digitado vezes 2 foi " + total);
Console.WriteLine($"O número digitado vezes 2 foi {total}");
Console.WriteLine("O número digitado vezes 2 foi " +(num*2));
Console.WriteLine("Fim de programa!");

