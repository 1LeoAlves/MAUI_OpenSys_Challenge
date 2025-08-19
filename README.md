# ExploradorDePaises

## Descrição do Projeto

O **ExploradorDePaises** é um aplicativo mobile multiplataforma desenvolvido com **.NET MAUI**, que permite navegar por uma lista de países e visualizar detalhes completos de cada um.  
O aplicativo consome dados de uma API pública de países (REST), exibindo informações como bandeira, nome comum e oficial, capital, região e moedas utilizadas.

O projeto segue a arquitetura **MVVM (Model-View-ViewModel)**, utilizando o **CommunityToolkit.Mvvm** para simplificar comandos, propriedades observáveis e navegação.

---

## Funcionalidades

1. **Lista de Países**
   - Carrega os países da API ao iniciar.
   - Exibe bandeira, nome comum e capital de cada país.
   - Seleção de um país navega para a tela de detalhes.

2. **Tela de Detalhes do País**
   - Exibe:
     - Bandeira em tamanho maior.
     - Nome comum e oficial.
     - Capital.
     - Região.
     - Moedas utilizadas (nome e símbolo).
   - Navegação realizada via Shell, passando os dados como query parameters para o `CountryDetailsViewModel`.

---

## Estrutura do Projeto

- **Models**: Contém as classes que representam os dados da API.
  - `Country`: Nome, capital, região, bandeira e moedas.
  - `Flags`: URLs das bandeiras.
  - `Currency`: Nome e símbolo das moedas.
  - `Name`: Estrutura com `Common` e `Official`.

- **Services**: Contém a classe `CountryService`, responsável por consumir a API e retornar a lista de países.

- **ViewModels**:
  - `CountriesViewModel`: Gerencia a lista de países, seleção e navegação.
  - `CountryDetailsViewModel`: Recebe os parâmetros de navegação e prepara os dados para exibição.

- **Views**:
  - `MainPage.xaml`: Lista de países.
  - `CountryDetailsPage.xaml`: Tela de detalhes do país.

- **CommunityToolkit.Mvvm**:
  - `[ObservableProperty]` para propriedades observáveis.
  - `[RelayCommand]` para comandos assíncronos.
  - Facilita o binding no XAML sem code-behind.

---

## Tecnologias Utilizadas

- [.NET MAUI](https://learn.microsoft.com/dotnet/maui/): Framework para apps multiplataforma (iOS, Android, Windows, Mac).
- [CommunityToolkit.Mvvm](https://learn.microsoft.com/dotnet/communitytoolkit/mvvm/introduction): Toolkit para MVVM simplificado.
- C# 12 / .NET 8.
- API pública de países (REST).

---

## Instalação e Configuração

1. Clone o repositório:

```bash
git clone https://github.com/seuusuario/ExploradorDePaises.git
cd ExploradorDePaises
```
2. Abra o projeto no Visual Studio 2022+ com suporte a MAUI.
3. Restaure os pacotes NuGet:
4. dotnet restore
5. Configure o dispositivo/emulador para rodar o aplicativo.
6. Compile e execute:

Android: Selecione um emulador ou dispositivo físico.
Windows: Rode como aplicativo Desktop.
iOS/macOS: Configurar emulador/macOS (Xcode necessário).

```bash
git clone https://github.com/seuusuario/ExploradorDePaises.git
cd ExploradorDePaises
```

## Como Testar

Ao abrir o aplicativo, a lista de países será carregada automaticamente.
Role a lista e clique em um país.
Você será redirecionado para a tela de detalhes, onde verá:
Bandeira em tamanho maior.
Nome comum e oficial.
Capital.
Região.
Moedas utilizadas.
Teste países diferentes para garantir que os dados são exibidos corretamente.

## Observações Técnicas

MVVM Puro: A lógica de navegação e dados está nos ViewModels, mantendo o XAML limpo.
Navegação via Shell: Dados são passados como query parameters para o CountryDetailsViewModel.
Serialização de Moedas: As moedas são enviadas como JSON para a tela de detalhes e desserializadas no ViewModel.
Bindings: Todas as propriedades no XAML usam binding com INotifyPropertyChanged gerado automaticamente pelo CommunityToolkit.

## Estrutura de Diretórios
ExploradorDePaises/
```bash
├── Models/
│   ├── Country.cs
│   ├── Currency.cs
│   ├── Flags.cs
│   └── Name.cs
├── Services/
│   └── CountryService.cs
├── ViewModels/
│   ├── CountriesViewModel.cs
│   └── CountryDetailsViewModel.cs
├── Views/
│   ├── MainPage.xaml
│   ├── MainPage.xaml.cs
│   ├── CountryDetailsPage.xaml
│   └── CountryDetailsPage.xaml.cs
├── App.xaml
├── AppShell.xaml
└── README.md
```

## Contato

Projeto desenvolvido por Leonardo Alves Moreno.
Qualquer dúvida ou sugestão, abra uma issue ou envie mensagem via GitHub.
