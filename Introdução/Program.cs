using System.ComponentModel;
using Introdução.Models;

Pessoa pessoa1 = new Pessoa();
pessoa1.Nome = "Leandro";
pessoa1.Idade = 25;
pessoa1.Apresentar(); // Saída: Olá, meu nome é Leandro e tenho 25 anos.

int a = 10;
int b = a;   // b recebe cópia do valor 10
b = 20;
// a continua 10, b é 20

// value types

// whole

int age = 30;
uint ageUInt = 30;
long ageLong = 30L;
ulong ageULong = 30UL;
short ageShort = 30;
ushort ageUShort = 30;
byte ageByte = 30;
sbyte ageSByte = 30;

Console.WriteLine($"Idade: {age}");

// decimal

float altura = 1.75f;
double peso = 70.5;
decimal salario = 2500.50m;

// boolean 
bool isActive = true;

// char
char inicial = 'L';

// date time
DateTime currentDate = DateTime.Now;


// reference types

// string 

string nome = "Leandro";

// object

// casting

object obj = new Pessoa() { Nome = "Leandro" };
Console.WriteLine(((Pessoa)obj).Nome);

// generic object
// object é o tipo base de todos os tipos em C#

object[] itens = new object[3];
itens[0] = 10; // int
itens[1] = "Leandro"; // string
itens[2] = new Pessoa() { Nome = "Maria" }; // Pessoa
Console.WriteLine(itens);

// is checking operator

foreach (var item in itens)
{
    if (item is Pessoa p)
    {
        Console.WriteLine($"Pessoa: {p.Nome}");
    }
    else if (item is string s)
    {
        Console.WriteLine($"String: {s}");
    }
    else if (item is int i)
    {
        Console.WriteLine($"Int: {i}");
    }
}

// array

Pessoa[] pessoas = {
    new Pessoa { Nome = "Carlos" },
    new Pessoa { Nome = "Julia" }
};

Console.WriteLine($"{pessoas[0].Nome}");

// list

var lista = new List<string> { "Leandro", "Maria", "João" };
lista.Add("Ana");
lista.Remove("João");

int[] valores = new int[3]; // cria um array com 3 posições (inicializa com 0)
valores[0] = 10;
valores[1] = 20;
valores[2] = 30;

// inference 

var name = "Leandro"; // string
var idade = 25;       // int

dynamic valor = 10;
valor = "agora sou string"; // sem erro de compilação

// --- operators ---

// arithmetic operators
int soma = 10 + 5; // 15
int subtracao = 10 - 5; // 5
int multiplicacao = 10 * 5; // 50
int divisao = 10 / 5; // 2
int modulo = 10 % 3; // 1

// comparison operators
bool igual = (10 == 10); // true
bool diferente = (10 != 5); // true
bool maior = (10 > 5); // true
bool menor = (10 < 5); // false
bool maiorOuIgual = (10 >= 10); // true
bool menorOuIgual = (10 <= 5); // false

// logical operators
bool x = true, y = false;
Console.WriteLine(x && y); // false
Console.WriteLine(x || y); // true
Console.WriteLine(!x);     // false

// assignment operators
int z = 10; // atribuição simples
z += 5; // x = x + 5; (x agora é 15)
z -= 3; // x = x - 3; (x agora é 12)
z *= 2; // x = x * 2; (x agora é 24)
z /= 4; // x = x / 4; (x agora é 6)
z %= 5; // x = x % 5; (x agora é 1)     

// conditional operator (ternary operator)
int idadeOperator = 20;
string resultado = (idadeOperator >= 18) ? "Maior de idade" : "Menor de idade";
Console.WriteLine(resultado); // Maior de idade

// math class
double raizQuadrada = Math.Sqrt(16); // 4
Math.Pow(3, 3); // 27
Math.Round(3.14159, 2); // 3.14

double numero = 2.71828;
Math.Ceiling(numero); // arredonda para cima
Math.Floor(numero); // arredonda para baixo