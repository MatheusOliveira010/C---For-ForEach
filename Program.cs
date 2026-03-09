/*int contador = 10;

while (contador >= 1)
{
    Console.WriteLine(contador);
    contador--;
}
Console.WriteLine("A contagem chegou ao fim!");

for (int i = 10; i >= 1; i--) // O padrão é usar a variavel (i)
{
    Console.WriteLine(i);
}
Console.WriteLine("A contagem chegou ao fim!");

List<string> funcionarios = new List<string>
{
    "João-Gerente -8500",
    "Maria-Analista de sistema-6200",
    "Carlos-Desenvolvedor-5500",
    "Ana-Designer-4800",
    "Pedro-Suporte técnico-3900",
    "Fernanda-Coordenadora de projetos-7300",
    "Ricardo-Contador-6000",
    "Juliana-RH-4500",
};

for (int i = 0; i < funcionarios.Count; i++)
{
    var nome = funcionarios[i].Split("-")[0];
    if (nome.Equals("Fernanda"))
    {
        Console.WriteLine($"Dados do funcionário buscado: {funcionarios[i]}");
        break;
    }
}

for (int i = 0; i < funcionarios.Count; i++)
{
    var salario = funcionarios[i].Split("-")[2];
    var salarioInt = int.Parse(salario);
    if (salarioInt > 5000)
    {
        continue;
    }
    Console.WriteLine($"Dados do funcionário buscado: {funcionarios[i]}");
}

foreach (string funcionario in funcionarios)
{
    var nome = funcionario.Split("-")[0];
    if (nome.Equals("Fernanda"))
    {
        Console.WriteLine($"Dados do funcionário buscado: {funcionario}");
        break;
    }
}

Console.WriteLine("PULANDO NÚMEROS");

for (int i = 1; i <= 20; i++)
{
    if (i % 3 == 0) // Se o número for múltiplo de 3, pule para a próxima iteração
    {
        continue;
    }
    Console.WriteLine(i);
} 

Console.WriteLine("Tabela de multiplicação do número 7");

int numero = 7;

for (int i = 1; i <= 10; i++)
{
    int resultado = numero * i;
    Console.WriteLine($"7 x {i} = {resultado}");
} 

Console.WriteLine("Tabela de multiplicação");

Console.Write("Informe de qual número você quer saber a tabuada: ");
int numero = int.Parse(Console.ReadLine());

    for (int i = 1; i <= 10; i++)
    {
        int resultado = numero * i;

        Console.WriteLine($"{numero} x {i} = {resultado}");
    }


List<int> notas = new List<int>();
int nota;
Console.WriteLine("Digite as notas dos participantes (0 a 10).");
Console.WriteLine("Digite um número negativo para encerrar.\n");
do
{
  Console.Write("Nota: ");
    nota = int.Parse(Console.ReadLine());
    if (nota >= 0 && nota <= 10)
{
        notas.Add(nota);
}
    else if (nota >= 0)
{
    Console.WriteLine("Nota inválida! Digite entre 0 e 10.");
}
} while (nota >= 0);

Console.WriteLine("RESULTADO FINAL");
for (int i = 0; i < notas.Count; i++)
{
    if (notas[i] < 6)
        Console.WriteLine($"Participante {i + 1}: Nota {notas[i]} - Reprovado");
    else
        Console.WriteLine($"Participante {i + 1}: Nota {notas[i]} - Aprovado");
} 

Console.WriteLine("O laço certo para o problema");

List<double> notas = new List<double>
        {
    8.5,
    6.2,
    9.1,
    5.8,
    7.4
        };

double mediaAprovação = 7.0;

foreach (double nota in notas)
{
    if (nota >= mediaAprovação)
    {
        Console.WriteLine($"O aluno com a média {nota} esta indo muito bem");
    } else
    {
        Console.WriteLine($"O aluno com a média {nota} está abaixo da média!");
    }
} 

Console.WriteLine("Quantos ímpares foram digitados ?");

int contador = 0;

Console.WriteLine("Digite 10 números: ");

for (int i = 1; i <= 10; i++)
{
    Console.Write($"Número {i}: ");
    int numero = int.Parse(Console.ReadLine());

    if (numero % 2 != 0) // Verificar se é impar
    {
        contador++;
    }
}
Console.WriteLine($"\nTotal de números ímpares digitados: {contador}"); */