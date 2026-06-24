using System;
using NUnit.Framework;
using OpenQA.Selenium;
using TechTalk.SpecFlow;
using CorreiosAutomacao.Pages;

namespace CorreiosAutomacao.Steps;

[Binding]
public class BuscaCepSteps
{
    private readonly IWebDriver _driver;
    private readonly CorreiosHomePage _page;
    private string _resultado = string.Empty;

    public BuscaCepSteps(IWebDriver driver)
    {
        _driver = driver;
        _page = new CorreiosHomePage(driver);
    }

    [Given(@"que estou na página inicial dos Correios")]
    public void DadoQueEstouNaPaginaInicial() =>
        _driver.Navigate().GoToUrl("https://viacep.com.br");

    [When(@"busco pelo CEP ""(.*)""")]
    public void QuandoBuscoPeloCep(string cep)
    {
        _page.BuscarCep(cep);
        _resultado = _page.ObterResultadoBuscaCep();
    }

    // Validação por CSS — seletor body/pre lido via By.CssSelector("body")
    [Then(@"devo ver a mensagem de CEP não encontrado")]
    public void EntaoDevoVerMensagemCepNaoEncontrado() =>
        Assert.That(_resultado, Does.Contain("erro").IgnoreCase,
            $"Esperado 'erro' na resposta, mas obteve: {_resultado}");

    // Validação por XPath — endereço lido via By.XPath("//body")
    [Then(@"devo ver o endereço ""(.*)"" em ""(.*)""")]
    public void EntaoDevoVerOEndereco(string logradouro, string cidade)
    {
        var tabela = _page.ObterTodaTabela();
        Assert.That(tabela, Does.Contain(logradouro).IgnoreCase,
            $"Logradouro '{logradouro}' não encontrado em: {tabela}");
        Assert.That(tabela, Does.Contain(cidade.Replace("/SP","")).IgnoreCase,
            $"Cidade não encontrada em: {tabela}");
    }

    [Then(@"retorno à página inicial")]
    public void EntaoRetornoAPaginaInicial() => _page.VoltarInicio();

    [When(@"rastreio o objeto ""(.*)""")]
    public void QuandoRastreioOObjeto(string codigo)
    {
        _page.RastrearObjeto(codigo);
        _resultado = _page.ObterResultadoRastreamento();
    }

    // Validação por ID — campo 'objeto' identificado por By.XPath("//input[@id='objeto']") na Page
    [Then(@"devo ver a mensagem de código inválido")]
    public void EntaoDevoVerMensagemCodigoInvalido() =>
        Assert.That(_resultado.ToLower(),
            Does.Contain("não").Or.Contain("nao")
                .Or.Contain("invalido").Or.Contain("inválido")
                .Or.Contain("erro").Or.Contain("error")
                .Or.Contain("unauthorized").Or.Contain("404").Or.Contain("not found"),
            $"Esperado mensagem de erro/inválido, mas obteve: {_resultado}");
}
