# Exemplos de Scripts IronPython para Navisworks

Estes scripts foram criados para serem usados com o plugin **Navisworks IronPython Reader**.

## Como usar
1. Copie esta pasta `Scripts` para a sua Máquina Virtual onde o Navisworks está instalado.
2. No Navisworks, abra a aba **IronPython Reader**.
3. Clique em **Reader** (ou "Run Script").
4. Selecione um dos arquivos `.py` abaixo.

## Scripts Disponíveis

### 01_HelloWorld.py
Exibe uma mensagem simples de "Olá". Serve para testar se o plugin e o Python estão funcionando corretamente.

### 02_CountSelection.py
Conta quantos itens estão atualmente selecionados na cena do Navisworks e exibe o número.
*Dica: Selecione alguns objetos no modelo antes de rodar este script.*

### 03_ModelInfo.py
Mostra o título e o nome do arquivo do modelo aberto atualmente.

## Variáveis Globais
O plugin injeta automaticamente a variável:
- `__navisworks__`: Corresponde ao `Autodesk.Navisworks.Api.Application.ActiveDocument`.

Você pode usar a API do Navisworks através desta variável.
Exemplo:
```python
doc = __navisworks__
selection = doc.CurrentSelection.SelectedItems
```
