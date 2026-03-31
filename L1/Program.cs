// Heurística 1 - Visibilidade do status:
// O sistema exibe continuamente o progresso do pedido com mensagens como
// [Passo 1 de 3], [Passo 2 de 3] e [Passo 3 de 3], além de resumos do item
// selecionado e do estado atual antes da confirmação.
//
// Heurística 2 - Controle e liberdade do usuário:
// Em todas as etapas o usuário pode digitar "voltar" para retornar à etapa
// anterior ou "cancelar" para encerrar o pedido imediatamente.
//
// Heurística 3 - Prevenção e tratamento de erros:
// Todas as entradas são validadas com mensagens claras para evitar falhas,
// incluindo tratamento para letras no lugar de números e códigos inválidos.

using System.Globalization;

var produtos = new Dictionary<int, (string Nome, decimal Preco)>
{
    { 1, ("Coxinha", 6.50m) },
    { 2, ("Pastel", 7.00m) },
    { 3, ("Pao de Queijo", 4.50m) },
    { 4, ("Sanduiche Natural", 9.00m) },
    { 5, ("Suco", 5.50m) },
    { 6, ("Refrigerante", 6.00m) },
    { 7, ("Cafe", 3.50m) },
    { 8, ("Bolo", 5.00m) },
    { 9, ("Salada de Frutas", 8.50m) },
    { 10, ("Agua", 3.00m) }
};

var culturaPtBr = new CultureInfo("pt-BR");
var pedidoCancelado = false;
var pedidoFinalizado = false;
var codigoProduto = 0;
var quantidade = 0;
var passoAtual = 1;

Console.OutputEncoding = System.Text.Encoding.UTF8;
Console.Title = "Caos na Cantina";

ExibirCabecalho();

do
{
    if (passoAtual == 1)
    {
        var concluido = false;

        do
        {
            ExibirPasso(1, "Escolha do produto");
            ExibirCardapio(produtos, culturaPtBr);
            Console.Write("Digite o codigo do produto (1 a 10): ");

            var entrada = Console.ReadLine()?.Trim() ?? string.Empty;
            var comando = InterpretarComando(entrada);

            if (comando == Comando.Cancelar)
            {
                pedidoCancelado = true;
                break;
            }

            if (comando == Comando.Voltar)
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Voce ja esta na primeira etapa do pedido.");
                Console.ResetColor();
                continue;
            }

            if (!int.TryParse(entrada, out var codigoInformado))
            {
                ExibirErro("Entrada invalida. Digite apenas numeros entre 1 e 10, ou use \"cancelar\".");
                continue;
            }

            if (!produtos.ContainsKey(codigoInformado))
            {
                ExibirErro($"Codigo {codigoInformado} nao encontrado. Os codigos validos vao de 1 a 10.");
                continue;
            }

            codigoProduto = codigoInformado;
            concluido = true;
            passoAtual = 2;
        }
        while (!concluido && !pedidoCancelado);
    }

    if (pedidoCancelado)
    {
        break;
    }

    if (passoAtual == 2)
    {
        var concluido = false;

        do
        {
            var produto = produtos[codigoProduto];

            ExibirPasso(2, "Quantidade");
            Console.WriteLine($"Produto selecionado: {produto.Nome} ({produto.Preco.ToString("C", culturaPtBr)})");
            Console.Write("Digite a quantidade desejada: ");

            var entrada = Console.ReadLine()?.Trim() ?? string.Empty;
            var comando = InterpretarComando(entrada);

            if (comando == Comando.Cancelar)
            {
                pedidoCancelado = true;
                break;
            }

            if (comando == Comando.Voltar)
            {
                passoAtual = 1;
                concluido = true;
                break;
            }

            if (!int.TryParse(entrada, out var quantidadeInformada))
            {
                ExibirErro("Quantidade invalida. Digite um numero inteiro maior que zero.");
                continue;
            }

            if (quantidadeInformada <= 0)
            {
                ExibirErro("Quantidade invalida. Informe um valor maior que zero.");
                continue;
            }

            quantidade = quantidadeInformada;
            concluido = true;
            passoAtual = 3;
        }
        while (!concluido && !pedidoCancelado);
    }

    if (pedidoCancelado)
    {
        break;
    }

    if (passoAtual == 3)
    {
        var concluido = false;

        do
        {
            var produto = produtos[codigoProduto];
            var total = produto.Preco * quantidade;

            ExibirPasso(3, "Confirmacao");
            Console.WriteLine("Revise seu pedido:");
            Console.WriteLine($"Produto   : {produto.Nome}");
            Console.WriteLine($"Quantidade: {quantidade}");
            Console.WriteLine($"Unitario  : {produto.Preco.ToString("C", culturaPtBr)}");
            Console.WriteLine($"Total     : {total.ToString("C", culturaPtBr)}");
            Console.WriteLine();
            Console.Write("Confirmar pedido? Digite \"sim\", \"nao\", \"voltar\" ou \"cancelar\": ");

            var entrada = Console.ReadLine()?.Trim() ?? string.Empty;
            var comando = InterpretarComando(entrada);

            if (comando == Comando.Cancelar)
            {
                pedidoCancelado = true;
                break;
            }

            if (comando == Comando.Voltar)
            {
                passoAtual = 2;
                concluido = true;
                break;
            }

            if (entrada.Equals("sim", StringComparison.OrdinalIgnoreCase))
            {
                pedidoFinalizado = true;
                concluido = true;
                break;
            }

            if (entrada.Equals("nao", StringComparison.OrdinalIgnoreCase))
            {
                Console.ForegroundColor = ConsoleColor.Yellow;
                Console.WriteLine("Pedido nao confirmado. Voltando para a escolha da quantidade.");
                Console.ResetColor();
                passoAtual = 2;
                concluido = true;
                break;
            }

            ExibirErro("Resposta invalida. Digite \"sim\", \"nao\", \"voltar\" ou \"cancelar\".");
        }
        while (!concluido && !pedidoCancelado && !pedidoFinalizado);
    }
}
while (!pedidoCancelado && !pedidoFinalizado);

Console.WriteLine();

if (pedidoFinalizado)
{
    var produto = produtos[codigoProduto];
    var total = produto.Preco * quantidade;

    Console.ForegroundColor = ConsoleColor.Green;
    Console.WriteLine("Pedido confirmado com sucesso!");
    Console.ResetColor();
    Console.WriteLine($"Resumo final: {quantidade}x {produto.Nome} - Total {total.ToString("C", culturaPtBr)}");
}
else
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine("Pedido cancelado. Ate a proxima!");
    Console.ResetColor();
}

static void ExibirCabecalho()
{
    Console.WriteLine("=================================");
    Console.WriteLine("        CAOS NA CANTINA");
    Console.WriteLine("=================================");
    Console.WriteLine("Comandos disponiveis em qualquer etapa:");
    Console.WriteLine("- Digite \"voltar\" para retornar");
    Console.WriteLine("- Digite \"cancelar\" para encerrar");
    Console.WriteLine();
}

static void ExibirPasso(int numero, string titulo)
{
    Console.WriteLine();
    Console.WriteLine($"[Passo {numero} de 3] {titulo}");
    Console.WriteLine(new string('-', 33));
}

static void ExibirCardapio(Dictionary<int, (string Nome, decimal Preco)> produtos, CultureInfo cultura)
{
    Console.WriteLine("Cardapio:");

    foreach (var produto in produtos)
    {
        Console.WriteLine($"{produto.Key,2} - {produto.Value.Nome,-18} {produto.Value.Preco.ToString("C", cultura)}");
    }

    Console.WriteLine();
}

static void ExibirErro(string mensagem)
{
    Console.ForegroundColor = ConsoleColor.Red;
    Console.WriteLine(mensagem);
    Console.ResetColor();
}

static Comando InterpretarComando(string entrada)
{
    if (entrada.Equals("voltar", StringComparison.OrdinalIgnoreCase))
    {
        return Comando.Voltar;
    }

    if (entrada.Equals("cancelar", StringComparison.OrdinalIgnoreCase))
    {
        return Comando.Cancelar;
    }

    return Comando.Nenhum;
}

enum Comando
{
    Nenhum,
    Voltar,
    Cancelar
}
