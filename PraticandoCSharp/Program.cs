// EXERCÌCIO 16 - CALCULANDO A ÁREA E O PERÍMETRO

double valorDePi = 3.14159; // Valor de Pi, aqui definido como 3.14159, mas poderia ser obtido de outras formas, como usando Math.PI.
double raio = 5.0; // Raio do círculo, aqui definido como 5.0, mas poderia ser qualquer valor.

// Calculando a área do círculo usando a fórmula A = π * r², mas 
double areaDoCirculo = valorDePi * raio * raio;

// Calculando o perímetro do círculo usando a fórmula P = 2 * π * r
double perimetroDoCirculo = 2 * valorDePi * raio;

Console.WriteLine("Raio: " + raio.ToString("F2")); // Exibindo o valor do raio com duas casas decimais.
Console.WriteLine("Área do círculo: " + areaDoCirculo.ToString("F2")); // Exibindo a área do círculo com duas casas decimais.
Console.WriteLine("Perímetro do círculo: " + perimetroDoCirculo.ToString("F2")); // Exibindo o perímetro do círculo com duas casas decimais.