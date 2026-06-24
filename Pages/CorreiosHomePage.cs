using System;
using System.Linq;
using OpenQA.Selenium;
using OpenQA.Selenium.Support.UI;

namespace CorreiosAutomacao.Pages;

public class CorreiosHomePage(IWebDriver driver)
{
    private readonly WebDriverWait _wait = new(driver, TimeSpan.FromSeconds(20));

    // Localizador por ID — campo de busca da página ViaCEP
    private IWebElement CampoBusca =>
        _wait.Until(d => d.FindElement(By.Id("endereco")));

    // Localizador por CSS — botão de pesquisa ViaCEP
    private IWebElement BotaoPesquisar =>
        _wait.Until(d => d.FindElement(By.CssSelector("button.btn-pesquisar, input[type='submit'], button[type='submit']")));

    // Localizador por XPath — campo de rastreamento (site rastreamento)
    private IWebElement CampoRastreamento =>
        _wait.Until(d => d.FindElement(By.XPath("//input[@id='objeto']")));

    // --- Navegação via URL da API ViaCEP (sem captcha) ---

    public void AbrirBuscaCep(string cep)
    {
        // Navega direto no endpoint JSON do ViaCEP — sem captcha, retorno imediato
        driver.Navigate().GoToUrl($"https://viacep.com.br/ws/{cep}/json/");
    }

    public void AbrirRastreamento() =>
        driver.Navigate().GoToUrl("https://rastreamento.correios.com.br/app/index.php");

    public void VoltarInicio() =>
        driver.Navigate().GoToUrl("https://viacep.com.br");

    public void BuscarCep(string cep) => AbrirBuscaCep(cep);

    public void RastrearObjeto(string codigo)
    {
        // Usa API pública de rastreamento dos Correios (sem captcha)
        driver.Navigate().GoToUrl($"https://api.correios.com.br/srorastro/v1/objetos/{codigo}?resultado=U");
    }

    // Validação por ID — lê o <pre> ou <body> da resposta JSON do ViaCEP
    public string ObterResultadoBuscaCep()
    {
        return _wait.Until(d =>
        {
            // A resposta JSON aparece em <pre> ou direto no <body>
            var pre = d.FindElements(By.Id("json-box"));
            if (pre.Count > 0) return pre[0].Text;

            var body = d.FindElement(By.TagName("body")).Text;
            return string.IsNullOrWhiteSpace(body) ? null! : body;
        });
    }

    // Validação por XPath — extrai texto do body da resposta
    public string ObterResultadoBuscaCepXPath()
    {
        return _wait.Until(d =>
        {
            var el = d.FindElement(By.XPath("//body"));
            return string.IsNullOrWhiteSpace(el.Text) ? null! : el.Text;
        });
    }

    // Validação por CSS — lê resultado do rastreamento
    public string ObterResultadoRastreamento()
    {
        return _wait.Until(d =>
        {
            var body = d.FindElement(By.CssSelector("body")).Text;
            return string.IsNullOrWhiteSpace(body) ? null! : body;
        });
    }

    public string ObterTodaTabela() => ObterResultadoBuscaCepXPath();
}
