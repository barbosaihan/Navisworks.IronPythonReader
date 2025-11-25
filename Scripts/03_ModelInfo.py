import clr
clr.AddReference("System.Windows.Forms")
from System.Windows.Forms import MessageBox

doc = __navisworks__
title = doc.Title
filename = doc.FileName

info = "Título: {}\nArquivo: {}".format(title, filename)
MessageBox.Show(info, "Informações do Modelo")
