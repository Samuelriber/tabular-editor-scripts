# README - Script de Exportacao do Modelo Power BI
### Arquivo: `ExportarModelo.cs`

---

## O que esse script faz?

Ele le o modelo de dados que esta aberto no **Tabular Editor 2** e gera um arquivo `.txt`
na sua **Area de Trabalho (Desktop)** contendo:

- Todo o codigo **Power Query (M)** de cada tabela
- Todas as **medidas DAX**
- Todos os **relacionamentos** entre tabelas
- Um **resumo** com os totais de cada item

Tudo automaticamente, sem precisar copiar nada na mao.

---

## Antes de comecar: o que voce precisa ter instalado

### 1. Power BI Desktop
O Power BI e o programa da Microsoft para criar relatorios e dashboards.
Voce precisa dele aberto com um arquivo `.pbix` (o arquivo do relatorio) antes de usar o script.

- Download gratuito: https://powerbi.microsoft.com/pt-br/desktop/

### 2. Tabular Editor 2 (gratuito)
O Tabular Editor e um programa separado que se conecta ao Power BI e permite
editar o modelo de dados com mais controle. A versao 2 e totalmente gratuita.

- Download: https://github.com/TabularEditor/TabularEditor/releases
- Baixe o arquivo chamado `TabularEditor.2.x.x.msi` (o mais recente)
- Instale normalmente como qualquer programa

---

## Passo a passo completo

### Passo 1 - Abra o seu arquivo no Power BI

1. Abra o **Power BI Desktop**
2. Abra o arquivo `.pbix` do seu relatorio
   *(File > Open > selecione o arquivo)*
3. Deixe o Power BI **aberto e minimizado** -- nao feche

> O Power BI precisa estar aberto porque o Tabular Editor vai se conectar a ele.

---

### Passo 2 - Abra o Tabular Editor e conecte ao Power BI

1. Abra o **Tabular Editor 2**
2. No menu superior, clique em **File**
3. Clique em **Open > From DB...**

   ![menu File > Open > From DB]

4. Uma janela vai abrir. Em **Server**, selecione ou digite o nome do servidor
   que aparece listado -- normalmente e algo como:

   ```
   localhost:NNNNN
   ```

   *(o numero muda toda vez que voce abre o Power BI -- sempre aparece na lista)*

5. Em **Database**, selecione o nome do seu arquivo `.pbix`
6. Clique em **OK**

> Se aparecer mais de uma opcao na lista de Server, escolha a que tem o nome
> do seu arquivo `.pbix` do lado.

---

### Passo 3 - Coloque o arquivo do script na pasta certa

O arquivo `ExportarModelo.cs` deve ficar salvo em:

```
C:\Users\SeuUsuario\Documents\Codigo do T.E 2\
```

Se essa pasta nao existir ainda:

1. Abra o **Explorador de Arquivos** (a pastinha na barra de tarefas)
2. Navegue ate `C:\Users\SeuUsuario\Documents\`
3. Clique com o botao direito > **Novo > Pasta**
4. Nomeie como `Codigo do T.E 2`
5. Mova o arquivo `ExportarModelo.cs` para dentro dessa pasta

---

### Passo 4 - Execute o script no Tabular Editor

1. No Tabular Editor, clique no menu **Advanced**
2. Clique em **Run Script (C# Script)...**

   ```
   Advanced > Run Script (C# Script)...
   ```

3. Uma janela de texto vai abrir
4. Clique em **Open** (icone de pasta) dentro dessa janela
5. Navegue ate `C:\Users\SeuUsuario\Documents\Codigo do T.E 2\`
6. Selecione o arquivo `ExportarModelo.cs` e clique em **Abrir**
7. O codigo vai aparecer na janela
8. Clique no botao **Run** (triangulo verde, como um "play")

---

### Passo 5 - Veja o resultado

Apos clicar em Run:

1. Uma mensagem vai aparecer dizendo **"Exportacao concluida!"** com o caminho do arquivo
2. O **Bloco de Notas (Notepad)** vai abrir automaticamente com o conteudo exportado
3. O arquivo `.txt` tambem fica salvo na sua **Area de Trabalho (Desktop)**
   com um nome no formato: `Modelo_20250519_143022.txt`

---

## Resumo visual do fluxo

```
Arquivo .pbix
     |
     v
Power BI Desktop (aberto)
     |
     v
Tabular Editor 2 (conectado via File > Open > From DB)
     |
     v
Advanced > Run Script > abre ExportarModelo.cs > Run
     |
     v
Arquivo .txt gerado na Area de Trabalho
```

---

## Problemas comuns

| Problema | O que fazer |
|---|---|
| Nao aparece nenhum servidor na lista do Tabular Editor | Verifique se o Power BI esta aberto com um arquivo |
| Erro ao executar o script | Verifique se o modelo esta conectado (deve aparecer tabelas na arvore da esquerda) |
| O arquivo .txt nao abriu no Notepad | Procure manualmente na Area de Trabalho pelo arquivo `Modelo_*.txt` |
| Mensagem de erro com "Expression" ou "null" | O modelo pode estar vazio ou sem medidas -- e normal se o arquivo .pbix for novo |

---

## Onde fica o arquivo gerado?

```
C:\Users\SeuUsuario\Desktop\Modelo_AAAAMMDD_HHMMSS.txt
```

Exemplo de nome real:
```
Modelo_20250519_143022.txt
```

O arquivo fica na **Area de Trabalho** toda vez que voce rodar o script.
Cada execucao gera um arquivo novo com data e hora no nome, entao nao sobrescreve o anterior.

---

*Script desenvolvido para uso interno com Tabular Editor 2 Free e Power BI Desktop.*
