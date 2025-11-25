import clr
clr.AddReference("System.Windows.Forms")
from System.Windows.Forms import MessageBox

# __navisworks__ é a variável global que representa o documento ativo (Autodesk.Navisworks.Api.Document)
doc = __navisworks__
selection = doc.CurrentSelection.SelectedItems

count = selection.Count

MessageBox.Show("Itens selecionados: " + str(count), "Contador de Seleção")
