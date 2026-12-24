# Praticando C#: variáveis e tipos

Exercícios resolvidos do curso **Praticando C#: variáveis e tipos**, da Alura. Estou aprendendo C# e .NET com foco em Back-End, e este repositório guarda a minha prática e o que aprendi em cada exercício.

## Exercício 7: Calculando a idade

Calcula a idade a partir do ano de nascimento, usando subtração de inteiros.

```csharp
int anoNascimento = 1997;
int anoAtual = 2026;
int idade = anoAtual - anoNascimento;

Console.WriteLine("Sua idade é: " + idade + " anos.");
```

**Saída:** `Sua idade é: 29 anos.`

**O que aprendi:** a subtração de anos só dá a idade correta se o aniversário já passou no ano atual.

## Exercício 8: Registro de doações

Guarda os dados de uma doação usando três tipos diferentes: `decimal`, `bool` e `char`.

```csharp
decimal valorRecebido = 500m;
bool doacaoAnonima = true;
char tipoDaConta = 'P';

Console.WriteLine("Valor recebido: R$" + valorRecebido);
Console.WriteLine("Doação anônima: " + doacaoAnonima);
Console.WriteLine("Tipo de conta: " + tipoDaConta);
```

**Saída:**
```
Valor recebido: R$500
Doação anônima: True
Tipo de conta: P
```

**O que aprendi:** `decimal` é o tipo indicado para dinheiro, e o `char` usa aspas simples.


## Exercício 9: Convertendo distâncias

Converte uma distância de milhas para quilômetros, usando multiplicação com `double`.

```csharp
double valorMilhas = 10;
double valorQuilometros = valorMilhas * 1.60934;

Console.WriteLine(valorMilhas + " milhas equivalem a " + valorQuilometros + " quilômetros.");
```

**Saída:** `10 milhas equivalem a 16,0934 quilômetros.`

**O que aprendi:** cada valor deve existir em um lugar só, dentro de uma variável com nome que diz a verdade. Um número solto no código (como o `10` repetido na conta e no texto) é fácil de esquecer numa alteração.


## Exercício 10: Convertendo horas para minutos

Converte um total de minutos em horas completas e minutos restantes, usando divisão e módulo com `int`.

```csharp
int minutos = 250;
int minutosPorHora = 60;
int horas = minutos / minutosPorHora;
int restantesMinutos = minutos % minutosPorHora;

Console.WriteLine("Tempo: " + horas + " horas e " + restantesMinutos + " minutos");
```

**Saída:** `Tempo: 4 horas e 10 minutos`

**O que aprendi:** a divisão entre inteiros (`/`) corta a parte decimal e dá as horas completas, e o `%` dá o que sobra. O valor 60 fica em uma variável com nome que diz o que ele é, em vez de solto nas contas.


## Exercício 11: Calculando a área de um retângulo

Calcula a área de um terreno retangular multiplicando largura e comprimento, usando `double`.

```csharp
double largura = 10.5;
double comprimento = 20.3;
double area = largura * comprimento;

Console.WriteLine("A área do terreno é: " + area + " metros quadrados.");
```

**Saída:** `A área do terreno é: 213,15 metros quadrados.`

**O que aprendi:** o resultado do cálculo também vai em uma variável, e o código usa só as variáveis na conta, sem números soltos.


## Exercício 12: Média de notas

Calcula a média aritmética de três notas, usando `float`.

```csharp
float nota1 = 7.2f;
float nota2 = 8.3f;
float nota3 = 9.1f;

float mediaDeNotas = (nota1 + nota2 + nota3) / 3;

Console.WriteLine("A média das notas é: " + mediaDeNotas);
```

**Saída:** `A média das notas é: 8,2`

**O que aprendi:** o `float` exige o sufixo `f` no número. Os parênteses fazem a soma acontecer antes da divisão, porque o C# calcula divisão e multiplicação antes de soma e subtração.


## Exercício 13: Convertendo tipos

Converte o peso de um container (`decimal`) em um número inteiro de veículos, usando conversão explícita.

```csharp
decimal pesoContainer = 18.75m;
int veiculosNecessarios = (int) pesoContainer;

Console.WriteLine("Veículos necessários: " + veiculosNecessarios);
```

**Saída:** `Veículos necessários: 18`

**O que aprendi:** ao converter de um tipo maior para um menor (`decimal` para `int`), a conversão é explícita, com o tipo entre parênteses, e a parte decimal é cortada, sem arredondar. Também percebi que o resultado do exercício (18) não cobre toda a carga na vida real, porque sobram 0,75 tonelada.



## Exercício 14: Controle de vidas em um jogo

Simula as vidas de um jogador, que perde uma vida ao errar e ganha uma ao acertar, usando `--` e `++`.

```csharp
int vidas = 5;
vidas--;
vidas++;
vidas++;
int vidasFinais = vidas;

Console.WriteLine("Vidas finais: " + vidasFinais);
```

**Saída:** `Vidas finais: 6`

**O que aprendi:** o `++` e o `--` sozinhos em uma linha somam ou subtraem 1 da variável, e uma tabela de rastreio (valor depois de cada linha) ajuda a prever o resultado. A variável `vidasFinais` precisa ser declarada depois das mudanças, senão guarda o valor antigo.



## Exercício 15: Aumento de salário

Calcula o novo salário de um funcionário a partir de um percentual de aumento, usando `decimal`.

```csharp
decimal salarioAtual = 1500.0m;
decimal percentualAumento = 10.0m;
decimal novoSalario = salarioAtual + (salarioAtual * percentualAumento / 100);

Console.WriteLine("O novo salário é de R$" + novoSalario.ToString("F2"));
```

**Saída:** `O novo salário é de R$1650,00`

**O que aprendi:** o `decimal` é o tipo indicado para dinheiro, e o número precisa do sufixo `m`. O `.ToString("F2")` formata o valor com sempre duas casas depois da vírgula.



## Exercício 16: Calculando a área e o perímetro

Calcula a área e o perímetro de um círculo a partir do raio, usando `double` e as fórmulas do enunciado.

```csharp
double valorDePi = 3.14159;
double raio = 5.0;

double areaDoCirculo = valorDePi * raio * raio;
double perimetroDoCirculo = 2 * valorDePi * raio;

Console.WriteLine("Raio: " + raio.ToString("F2"));
Console.WriteLine("Área do círculo: " + areaDoCirculo.ToString("F2"));
Console.WriteLine("Perímetro do círculo: " + perimetroDoCirculo.ToString("F2"));
```

**Saída:**
```
Raio: 5,00
Área do círculo: 78,54
Perímetro do círculo: 31,42
```

**O que aprendi:** uma fórmula matemática vira código com variáveis e multiplicações, sem números soltos além dos que fazem parte da própria fórmula. O `.ToString("F2")` controla como o número aparece, com sempre duas casas depois da vírgula.
