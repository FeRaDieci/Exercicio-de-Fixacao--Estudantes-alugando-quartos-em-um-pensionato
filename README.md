<h1 align="center" style="font-weight: bold;">Curso de C#: Exercício de Fixação: Estudantes alugando quartos em um pensionato 🏨</h1>

<p align="center">
 <a href="#technologies">Tecnologias</a> • 
 <a href="#started">Como utilizar</a> • 
 <a href="#routes">Entradas e saídas</a> •
 <a href="#license">Licença</a> 
</p>

<p align="center">
    <b>Esse repositório é um dos três exercícios de fixação do capítulo de comportamento de memória, arrays e listas do curso que estou fazendo de C# </b>
</p>

<h2 id="technologies">💻 Tecnologias</h2>

- Linguagem C#
- .NET SDK 10 (Suporte a longo prazo)
- Microsoft Visual Studio 18

<h2 id="started">🚀 Como utilizar</h2>

<h3>Pré requisitos</h3>

- Baixar o [.NET SDK 10](https://dotnet.microsoft.com/en-us/download), o pacote completo de ferramentas, compiladores e bibliotecas. Necessário para executar e rodas programas feitos em C#
<img width="1874" height="893" alt="image" src="https://github.com/user-attachments/assets/9684f3fe-2b0a-4c9d-b805-30b3f11adc63" />

<img width="459" height="169" alt="image" src="https://github.com/user-attachments/assets/a2b302f9-b7d0-435e-ac79-520c98ab42e5" />

<img width="646" height="492" alt="image" src="https://github.com/user-attachments/assets/0d3e5d39-0156-4558-b09c-37e8ef514950" />



- Baixar e descompactar o arquivo ZIP do repositório no botão verde Code na página do repositório
<img width="950" height="685" alt="image" src="https://github.com/user-attachments/assets/ba489a76-cf19-4f06-b8df-def2bb796116" />

- Salve a pasta do projeto em um local de preferência que saiba onde encontrar outra hora

<h3>Execução</h3>

- Entre na pasta onde salvou o repositório, em seguida entre na pasta "BoardingHouseForStudents"

- Para encontrar o caminho do projeto sem o próprio arquivo entre na pasta e clique no caminho dela no topo do Explorador de Arquivos e copie com Ctrl + C (o exemplo usa o caminho do projeto de outro repositório do meu GitHub):
<img width="1794" height="992" alt="image" src="https://github.com/user-attachments/assets/d7ce1802-a37d-478c-9630-2fc38649c19b" />


- Abra o seu Prompt de Comando (CMD)
- Abaixo, estão os comandos que são necessários para executar o programa, o caminho entre aspas do primeiro comando deve ser substituído pelo caminho que você copiou anteriormente no passo do Explorador de Arquivos (o nome da última pasta do caminho e do arquivo .csproj já estão corretos)
- As aspas no caminho do arquivo são necessárias apenas se o caminho conter espaços

O caminho da pasta que você copiou deve substituir o caminho entre aspas desse comando
```cmd
cd /d "Caminho da pasta do projeto\BoardingHouseForStudents"
```
Esse comando você pode copiar direto
```cmd
dotnet run --project StudentsAndBoardingHouse.csproj
```
<h2 id="routes">⌨ Entradas, saídas e funcionamentos</h2>

- O programa pede quantos estudantes fictícios de 1 a 10 vão alugar quartos em um pensionato fictício
- Depois, pede os nome, email e numero do quarto desses estudantes
- O programa verifica todas as entradas, se estão válidas (dentro de um escopo numérico válido, se está vazio...)
- O programa não verifica quando um mesmo quarto é escolhido mais de uma vez, quando ocorre, o que ocupava o quarto sai e o novo entra no lugar, "gasta" um estudante pra alugar quarto
- Por fim, o programa lista todos os estudantes e seus quartos, em ordem numérica crescente

EXEMPLOS:
```
Quantos estudantes vão alugar quartos? Há quartos para até dez estudantes.

Não é possível ter menos que 1 aluno e nem tem quartos para mais de 10. Tente novamente
Quantos estudantes vão alugar quartos ? Há quartos para até dez estudantes. 100

Não é possível ter menos que 1 aluno e nem tem quartos para mais de 10. Tente novamente
Quantos estudantes vão alugar quartos ? Há quartos para até dez estudantes. 3

Aluguel #1:
Nome do estudante: Ana
Email do estudante: ana@email.com
Quarto (1 a 10): 6

Aluguel #2:
Nome do estudante: Bartolomeu
Email do estudante: barto@email.com
Quarto (1 a 10): 2

Aluguel #3:
Nome do estudante: Cristina
Email do estudante: cris@email.com
Quarto (1 a 10): 10

Quartos ocupados:
2: Bartolomeu, barto@email.com
6: Ana, ana@email.com
10: Cristina, cris@email.com
```

```
Quantos estudantes vão alugar quartos? Há quartos para até dez estudantes. 3

Aluguel #1:
Nome do estudante: David
Email do estudante: david@email.com
Quarto (1 a 10): 3

Aluguel #2:
Nome do estudante: Emanuel
Email do estudante: emanuel@email.com
Quarto (1 a 10): 5

Aluguel #3:
Nome do estudante: Fernando
Email do estudante: fernando@email.com
Quarto (1 a 10): 5

Quartos ocupados:
3: David, david@email.com
5: Fernando, fernando@email.com
```


<h2 id="license">📄 Licença</h2>
<h4>Licença MIT. <a href="LICENSE.txt">Clique para saber mais</a></h4>
