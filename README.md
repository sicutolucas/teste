# Automação de Testes – Busca CEP Correios

Projeto de automação utilizando **C#**, **SpecFlow** e **NUnit** com Selenium WebDriver.

## Pré-requisitos

- [.NET 8 SDK](https://dotnet.microsoft.com/download)
- Google Chrome instalado
- Visual Studio 2022 com extensão **SpecFlow for Visual Studio**

## Estrutura

```
CorreiosAutomacao/
├── Features/
│   └── BuscaCep.feature       # Cenários BDD (Gherkin)
├── Hooks/
│   └── WebDriverHooks.cs      # Setup/Teardown do WebDriver
├── Pages/
│   └── CorreiosHomePage.cs    # Page Object Model
├── Steps/
│   └── BuscaCepSteps.cs       # Step Definitions
├── specflow.json
└── CorreiosAutomacao.csproj
```

## Localizadores utilizados

| Tipo       | Onde é usado                              | Trecho de código                                        |
|------------|-------------------------------------------|---------------------------------------------------------|
| **ID**     | Campo de busca de CEP                     | `By.Id("cep")`                                          |
| **XPath**  | Campo de rastreamento                     | `By.XPath("//input[@placeholder='...']")`               |
| **CSS**    | Botões e área de resultado                | `By.CssSelector("button[data-testid='...']")`           |

## Otimizações aplicadas

- `WebDriverWait` com `ExpectedConditions` — sem `Thread.Sleep`
- Uma única instância do browser por cenário via injeção de dependência (`BoDi`)
- Page Object Model — sem duplicação de localizadores
- Suporte a modo headless (descomentar linha em `WebDriverHooks.cs`)

## Como executar

```bash
dotnet restore
dotnet test
```

Ou pelo Visual Studio: **Test Explorer → Run All Tests**

## Comandos Git – versionamento

### Primeiro commit (novo repositório)

```bash
git init
git add .
git commit -m "feat: automacao busca CEP correios"
git remote add origin https://github.com/<usuario>/correios-automacao.git
git push -u origin main
```

### Atualização contínua (servidor de automação / CI)

```bash
git status
git add .
git commit -m "feat: automacao busca CEP correios"
git pull origin main --rebase
git push origin main
```

### Usando branch de feature

```bash
git checkout -b feature/automacao-busca-cep
git add .
git commit -m "feat: automacao busca CEP correios"
git push -u origin feature/automacao-busca-cep
# Abrir Pull Request no GitHub para merge em main
```

## Modo headless (CI/CD)

Edite `Hooks/WebDriverHooks.cs` e descomente:

```csharp
options.AddArgument("--headless=new");
```
