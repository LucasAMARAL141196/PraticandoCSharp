// EXERCÌCIO 15 - AUMENTO DE SALÁRIO

decimal salarioAtual = 1500.0m;// Salário atual do funcionário
decimal percentualAumento = 10.0m;// Percentual de aumento do salário
decimal novoSalario = salarioAtual + (salarioAtual * percentualAumento / 100);// Cálculo do novo salário após o aumento

Console.WriteLine("O novo salário é de R$" + novoSalario.ToString("F2"));// Exibe o novo salário formatado com duas casas decimais

// o .ToString("F2") é usado para formatar o valor do novo salário com duas casas decimais,
// garantindo que seja exibido de forma adequada para valores monetários.