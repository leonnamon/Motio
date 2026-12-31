<p align="center">
  <img src="docs/motio.png" width="100%" alt="MOTIO • O que vamos automatizar hoje? Mia acena para você.">
</p>

<h2 align="center">Oi, eu sou a Mia! 💙</h2>

<p align="center">
  Sabe aquela tecla que você já apertou umas mil vezes?<br>
  Pode soltar. Daqui pra frente, eu repito pra você.
</p>

<p align="center">
  <a href="https://raw.githubusercontent.com/leonnamon/Motio/main/dist/Motio.exe"><img src="docs/baixar.svg" width="296" alt="Baixar o MOTIO para Windows · v0.1.0 · .exe"></a><br>
  <sub>É só abrir <a href="https://raw.githubusercontent.com/leonnamon/Motio/main/dist/Motio.exe"><code>Motio.exe</code></a>. Não precisa instalar.</sub>
</p>

<table align="center">
  <tr>
    <td align="center" width="33%">
      <img src="docs/clique.png" width="225" alt="Mia com a mão no mouse"><br>
      <strong>Auto Click</strong> · <kbd>F6</kbd><br>
      <sub>Eu clico onde você escolher.</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/teclado.png" width="225" alt="Mia digitando"><br>
      <strong>Auto Keyboard</strong> · <kbd>F7</kbd><br>
      <sub>Repito teclas e combinações.</sub>
    </td>
    <td align="center" width="33%">
      <img src="docs/macro.png" width="225" alt="Mia comemorando"><br>
      <strong>Macro Studio</strong> · <kbd>F9</kbd><br>
      <sub>Grave uma sequência e eu faço de novo.</sub>
    </td>
  </tr>
</table>

<p align="center">
  <kbd>F6</kbd>, <kbd>F7</kbd> e <kbd>F9</kbd> são os atalhos de início padrão.<br>
  Quer usar outras teclas? Troque os atalhos em <strong>Configurações → Atalhos globais</strong>.<br>
  Use o mesmo atalho para iniciar, pausar ou continuar.<br>
  <kbd>F8</kbd> <strong>para tudo</strong> e me dá uma folguinha. 💤
</p>

---

**Primeiro teste?** Abra um documento em branco e use o atalho do **Auto Keyboard** (**F7** por padrão). Eu começo repetindo a tecla **R** a cada 100 ms. Use **F8** antes de trocar de janela.

<details>
<summary>Como conferir o download?</summary>

O executável portátil da versão 0.1.0 não tem assinatura digital. Para conferir o arquivo, abra o PowerShell na pasta onde salvou o MOTIO e execute `Get-FileHash .\Motio.exe -Algorithm SHA256`. O resultado deve ser igual a este valor.

```text
4DAADC1F7A4ED61E1CEA4BC8D81248DEA8B6E15FAA52C5B9F6178B400FEC3235
```

</details>

<details>
<summary>Onde ficam minhas macros?</summary>

As macros que você salvar, as preferências e o histórico ficam no seu PC, em `%LOCALAPPDATA%\Motio\perfil.xml`. A gravação captura cliques e teclas na janela escolhida. Pause antes de digitar senhas.

</details>

<p align="center"><sub>Um projeto pessoal sem fins lucrativos. Use apenas onde a automação for permitida.</sub></p>
