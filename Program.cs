
string nomeAluno = "Evellyn";
int notaGeral = 85;
double mediaExigida = 70.0;

// Definição da constante
const int CARGA_HORARIA = 60;

// Conversão com casting explícito
double notaDouble = (double)notaGeral;

Console.WriteLine($"Nome do aluno: {nomeAluno}");
Console.WriteLine($"Nota geral: {notaGeral}");


void ExibirCargaHoraria()
{
    Console.WriteLine(CARGA_HORARIA);
}

string ObterStatusPadrao()
{
    return "Em progresso";
}

bool VerificarAprovacao(int nota, double media)
{
    return nota >= media;
}

// Para criar metodo precisa de:

// tipo_de_dado_de_retorno nome_do_metodo(parametros)

