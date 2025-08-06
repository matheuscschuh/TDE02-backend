
Console.WriteLine("Digite um número: ");
double num1 = Convert.ToDouble(Console.ReadLine());

Console.WriteLine("Digite o segundo número: ");
double num2 = Convert.ToDouble(Console.ReadLine());

double soma = num1 + num2;      
double sub = num1 - num2;  
double mul = num1 * num2;
double div = num1 / num2;   

Console.WriteLine("A soma de " + num1 + " e " + num2 + " é igual a " + soma);
Console.WriteLine($"A subtracao de {num1} e {num2} é igual a {sub}");
Console.WriteLine("a multiplicação de {0} com {1} é igual a {2} ", num1, num2, mul);
Console.WriteLine("a divisão de {0} com {1} é igual a {2} ", num1, num2, div);

