// EXERCÌCIO 10 - CONVERTENDO HORAS PARA MINUTOS
int minutos = 250; // Exemplo de valor em minutos
int minutosPorHora = 60; // Número de minutos em uma hora
int horas = minutos / minutosPorHora; // Calculando o número de horas
int restantesMinutos = minutos % minutosPorHora; // Calculando os minutos restantes

Console.WriteLine("Tempo: " + horas + " horas e " + restantesMinutos + " minutos"); // Exibindo o resultado no console