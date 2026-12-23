// EXERCÌCIO 14 - CONTROLE DE VIDAS EM UM JOGO

int vidas = 5;// Inicialmente, o jogador tem 5 vidas
vidas--;// O jogador perde uma vida
vidas++;// O jogador ganha uma vida
vidas++;// O jogador ganha mais uma vida
int vidasFinais = vidas;// Armazena o número final de vidas do jogador

Console.WriteLine("Vidas finais: " + vidasFinais);// Exibe o número final de vidas do jogador