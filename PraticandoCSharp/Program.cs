// EXERCÌCIO 13 - CONVERTENDO TIPOS

decimal pesoContainer = 18.75m;
int veiculosNecessarios = (int) pesoContainer; // Conversão explícita: decimal para int corta a parte decimal (18.75 vira 18)

Console.WriteLine("Veículos necessários: " + veiculosNecessarios);