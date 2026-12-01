using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing.Imaging.Effects;
using System.Text;
using ProjetoVenda.modelo;
using QuestPDF.Fluent;
using QuestPDF.Helpers;
using QuestPDF.Infrastructure;

namespace ProjetoVenda.controle
{
    internal class Relatorio
    {
        public void salvarPdf(Document documento)
        {

            string pasta = Path.GetTempPath();
            string nomeArquivo = $"doc_{Guid.NewGuid()}.pdf";
            string caminho = Path.Combine(pasta, nomeArquivo);

            documento.GeneratePdf(caminho);

            // Abre o documento
            Process.Start(new ProcessStartInfo
            {
                FileName = caminho,
                UseShellExecute = true
            });

            //var dialogo = new SaveFileDialog
            //{
            //    Title = "Salvar Documento",
            //    FileName = "nota.pdf",
            //    Filter = "PDF|*.pdf"
            //};
            //if (dialogo.ShowDialog() == DialogResult.OK)
            //{
            //    var documento = gerarNota();
            //    documento.GeneratePdf(dialogo.FileName);
            //}
        }

        public Document gerarNota(List<Item> itens)
        {
            DateTime data = DateTime.Now;

            var documento = Document.Create(conteudo => { // criando o documento

                conteudo.Page(pagina => {
                    pagina.Size(PageSizes.A6);
                    pagina.PageColor(QuestPDF.Infrastructure.Color.FromHex("f7f7c7"));
                    pagina.Margin(1, QuestPDF.Infrastructure.Unit.Centimetre);
                    pagina.DefaultTextStyle(font => font.FontSize(10));

                    //repete em todas as paginas
                    pagina.Header().Column(coluna => {
                        coluna.Item().AlignCenter().Text("Cupom de Venda").FontSize(18);
                        coluna.Item().LineHorizontal(2);
                        coluna.Item().PaddingBottom(10).Text("Mercadinho da Esquina").Bold();
                        coluna.Item().AlignCenter().Text("Rua das Flores - 7070 - Sorocaba/SP").FontSize(5);
                        coluna.Item().LineHorizontal(0.5f);

                    });

                    //conteúdo da página
                    // Cabeçalho dos itens
                    pagina.Content().Column(coluna =>
                    {
                        coluna.Item().Row(linha =>
                        {
                            linha.ConstantItem(20).Text("Item").FontSize(8);
                            linha.RelativeItem(3).Text("Descrição").FontSize(8);
                            linha.ConstantItem(20).Text("Qtd").FontSize(8);
                            linha.RelativeItem().Text("Preço").FontSize(8);
                            linha.RelativeItem().Text("Total").FontSize(8);
                        });
                        coluna.Item().LineHorizontal(0.5f);


                        //os itens descritos
                        for (int i = 0; i < itens.Count; i++)
                        {
                            Item item = itens[i];

                            coluna.Item().Row(linha => {
                                linha.ConstantItem(20).Text($"{i + 1}").FontSize(8);
                                linha.RelativeItem(3).Text(item.nomeProduto).FontSize(8);
                                linha.ConstantItem(20).Text($"{item.quantidade}").FontSize(8);
                                linha.RelativeItem().Text($"{item.precoReal:c2}").FontSize(8);
                                linha.RelativeItem().Text($"{item.subtotal:c2}").FontSize(8).AlignRight();
                            });
                        }
                        coluna.Item().LineHorizontal(0.5f);

                        decimal total = itens.Sum(item => item.subtotal);

                        coluna.Item().Row(linha =>
                        {
                            linha.RelativeItem().Text("Total").FontSize(8);
                            linha.RelativeItem().Text($"{total:c2}").FontSize(8).AlignRight();
                        });

                    });

                    //repete em todas as paginas
                    //Rodapé
                    pagina.Footer().Column(coluna =>
                    {
                        coluna.Item().LineHorizontal(0.5f);
                        coluna.Item().Text($"Data: {data: dd/MM/yyy HH:mm:ss} ").Bold();
                        coluna.Item().Text("Compre mais itálico").Italic();
                        coluna.Item().Text("todos os produtos são de propcedência duvidosa").FontSize(1);
                    });
                });
            });
            return documento;
        }

        private void resumo(IContainer conteudo, List<Venda> listaDeVendas)
        {
            int quantidadeDeVendas = listaDeVendas.Count();
            Venda? maiorVenda = listaDeVendas.OrderByDescending(venda => venda.total).FirstOrDefault();
            Venda? menorVenda = listaDeVendas.OrderBy(venda => venda.total).FirstOrDefault();

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .Padding(8)
                .DefaultTextStyle(e=> e.FontColor(Colors.White))
                .Text("RESUMO GERAL");

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Maior Venda: {maiorVenda.total:C2}");
                    linha.RelativeItem().Text($"Menor Venda: {menorVenda.total:C2}");
                    linha.RelativeItem().Text($"Total de vendas: {quantidadeDeVendas}");
                });
            });

        }

        private void rankFuncionarios(IContainer conteudo, List<Venda> listaDeVendas)
        {
            var funcionarios = listaDeVendas.GroupBy(venda => new
            {
                venda.cod_funcionario,
                venda.nomeFuncionario
            }).Select(grupo => new
            {
                cod_funcionario = grupo.Key.cod_funcionario,
                nome = grupo.Key.nomeFuncionario,
                quantidadeVendas = grupo.Count(),
                total = grupo.Sum(venda=> venda.total)
            }).OrderByDescending(funcionario=>funcionario.total).ToList();

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .Padding(8)
                .DefaultTextStyle(e=> e.FontColor(Colors.White))
                .Text("RANKING DOS FUNCIONARIOS");

                coluna.Spacing(10);

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(30);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("#");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Cod");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Nome");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Qtd");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Total").AlignRight();
                    });
                    int posicao = 1;
                    foreach(var funcionario in funcionarios)
                    {
                        tabela.Cell().Text($"{posicao}°");
                        tabela.Cell().Text($"{funcionario.cod_funcionario}");
                        tabela.Cell().Text($"{funcionario.nome}");
                        tabela.Cell().Text($"{funcionario.quantidadeVendas}");
                        tabela.Cell().Text($"{funcionario.total:C2}").AlignRight();
                        posicao++;
                    }
                });

            });

        }

        private void rankProdutos(IContainer conteudo, List<Venda> listaDeVendas)
        {
            var produtos = listaDeVendas.SelectMany(venda =>
                venda.itens.Select(item => new
                {
                    venda = venda,
                    item = item
                })
            ).GroupBy(registro => new
            {
                registro.item.cod_produto,
                registro.item.nomeProduto,
                registro.item.marcaProduto
            }).Select(grupo => new
            {
                codigo = grupo.Key.cod_produto,
                nome = grupo.Key.nomeProduto,
                marca = grupo.Key.marcaProduto,
                quantidade = grupo.Sum(item => item.item.quantidade),
                quantidadeVendas = grupo.Select(venda => venda.venda.cod_venda).Distinct().Count(),
                total = grupo.Sum(venda => venda.item.subtotal)
            }).OrderByDescending(produto => produto.total).ToList();


            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .Padding(8)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                .Text("RANKING DOS PRODUTOS");

                coluna.Spacing(10);

                coluna.Item().Table(tabela =>
                {
                    tabela.ColumnsDefinition(coluna =>
                    {
                        coluna.ConstantColumn(30);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn(2);
                        coluna.RelativeColumn(2);
                        coluna.ConstantColumn(40);
                        coluna.ConstantColumn(40);
                        coluna.RelativeColumn();
                    });
                    tabela.Header(cabecalho =>
                    {
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("#");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Cod");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Nome");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Marca");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("QTD");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Vendas");
                        cabecalho.Cell().Background(Colors.Grey.Lighten1).BorderBottom(0.5f).Text("Total").AlignRight();
                    });
                    int posicao = 1;
                    foreach (var produto in produtos)
                    {
                        tabela.Cell().Text($"{posicao}°");
                        tabela.Cell().Text($"{produto.codigo}");
                        tabela.Cell().Text($"{produto.nome}");
                        tabela.Cell().Text($"{produto.marca}");
                        tabela.Cell().Text($"{produto.quantidade}");
                        tabela.Cell().Text($"{produto.quantidadeVendas}");
                        tabela.Cell().Text($"{produto.total:C2}").AlignRight();
                        posicao++;
                    }
                });

            });

        }

        private void demonstrativo(IContainer conteudo, List<Venda> listaDeVendas)
        {
            decimal totalVendido = listaDeVendas.Sum(venda => venda.total);
            decimal taxa = 0.04m;
            decimal imposto = totalVendido * (decimal)(taxa);

            // CMV - Custo de Mercadoria Vendida
            decimal custoMercadoriaVendida = 0.24m;
            decimal custoMercadoria = custoMercadoriaVendida * totalVendido - totalVendido;

            conteudo.Column(coluna =>
            {
                coluna.Item()
                .PaddingTop(15)
                .Background(Colors.LightBlue.Darken1)
                .Border(0.5f, Colors.LightGreen.Darken2)
                .Padding(8)
                .DefaultTextStyle(e => e.FontColor(Colors.White))
                //.Text("DEMONSTRATIVO DO RESULTADO DO EXERCÍRIO (DRE)");
                .Text("DEMONSTRATIVO DE VENDAS (DRE)");


                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Faturamento").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{totalVendido:C2}").AlignRight().FontSize(16).Bold();
                });

                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Imposto {taxa*100}%").FontSize(16);
                    linha.RelativeItem().Text($"{imposto:C2}").AlignRight().FontSize(16);
                });
                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Receita Líquida").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{totalVendido - imposto:C2}").AlignRight().FontSize(16).Bold();
                });
                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Custo de Mercadoria Vendida").FontSize(16);
                    linha.RelativeItem().Text($"{custoMercadoria:C2}").AlignRight().FontSize(16);
                });
                coluna.Item().Row(linha =>
                {
                    linha.RelativeItem().Text($"Lucro Bruto").FontSize(16).Bold();
                    linha.RelativeItem().Text($"{(totalVendido - imposto) + custoMercadoria:C2}").AlignRight().FontSize(16).Bold();
                });

            });

        }

        public Document gerarRelatorioMensal(List<Venda> listaDeVendas)
        {
            DateTime data = DateTime.Now;
            int quantidadeDeVendas = listaDeVendas.Count();

            DateTime dataInicial = (quantidadeDeVendas < 1) ? data : listaDeVendas.Min(venda => venda.data);
            DateTime dataFinal = (quantidadeDeVendas < 1) ? data : listaDeVendas.Max(venda => venda.data);

            // criando o documento
            var documento = Document.Create(conteudo => {
                conteudo.Page(pagina =>
                {
                    pagina.Size(PageSizes.A4);
                    pagina.Margin(10);
                    pagina.DefaultTextStyle(estilo => estilo.FontSize(12));

                    // cabeçalho
                    pagina.Header().Column(coluna =>
                    {
                        coluna.Item().Text("Relatório Mensal").AlignCenter().FontSize(18);
                        coluna.Item().Text("Mercadinho Maçã de Ouro");
                        coluna.Item().Text($"Período: {dataInicial:dd/MM/yyyy} a {dataFinal:dd/MM/yyyy}");
                        coluna.Item().LineHorizontal(1f);

                    });

                    // conteudo principal
                    pagina.Content().Column(coluna =>
                    {
                        if (quantidadeDeVendas < 1)
                        {
                            coluna.Item().PaddingTop(15).Text("Não há registro de vendas!");
                            return;
                        }

                        // resumo
                        coluna.Item().Element(conteudo => resumo(conteudo, listaDeVendas));

                        // rank funcionarios
                        coluna.Item().Element(conteudo => rankFuncionarios(conteudo, listaDeVendas));

                        // rank produtos
                        coluna.Item().Element(conteudo => rankProdutos(conteudo, listaDeVendas));

                        // demonstrativo
                        coluna.Item().Element(conteudo => demonstrativo(conteudo, listaDeVendas));

                    });

                    pagina.Footer().Column(coluna =>
                    {
                        coluna.Item().LineHorizontal(1f);
                        coluna.Item().Row(linha =>
                        {
                            linha.RelativeItem().Text($"Gerado em: {data:dd/MM/yyyy HH:mm:ss}");
                            linha.RelativeItem().AlignRight().Text(texto =>
                            {
                                texto.Span("Pagina ");
                                texto.CurrentPageNumber();
                                texto.Span(" de ");
                                texto.TotalPages();
                            });
                        });
                    });


                });

            });
            return documento;
        }

    }
}
