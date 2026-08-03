// See https://aka.ms/new-console-template for more information

// Fazer o programa cálculos onde deverá fazer o seguinte:
// Receber dois números (num1,num2)
// Calcular a soma, subtração, multiplicação, divisão e potência
// dos dois números e mostrar os 5 resultados na sequência.

int num, total;  // inteiro num, total
Console.WriteLine("O dobro de um número!");  // Escreva("O dobro de um número!")
Console.WriteLine("");
num = int.Parse(Console.ReadLine()); // Leia(num)
Console.ReadLine();
total = num * 2;
Console.WriteLine("O número digitado vezes 2 foi " + total);
Console.WriteLine($"O número digitado vezes 2 foi {total}");
Console.WriteLine("O número digitado vezes 2 foi " + (num * 2));
Console.WriteLine("Fim de programa!");
