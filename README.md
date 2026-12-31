<p align="center">
  <img src="docs/motio.png" width="100%" alt="MOTIO • O que vamos automatizar hoje? Mia acena para você.">
</p>

<h2 align="center">Oi, eu sou a Mia! 💙</h2>

<p align="center">
  Sabe aquela tecla que você já apertou umas mil vezes?<br>
  Pode soltar. Daqui pra frente, eu repito pra você.
</p>

<p align="center">
  <strong><a href="https://github.com/leonnamon/Motio/raw/main/dist/MOTIO-v0.1.0-Windows.zip">↓ Baixar o MOTIO para Windows</a></strong> · v0.1.0<br>
  <sub>Extraia o ZIP e abra <code>Motio.exe</code>. Não precisa instalar.</sub>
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
  Use o mesmo atalho para iniciar, pausar ou continuar.<br>
  <kbd>F8</kbd> <strong>para tudo</strong> e me dá uma folguinha. 💤
</p>

---

**Primeiro teste?** Abra um documento em branco e aperte **F7**. Por padrão, eu repito a tecla **R** a cada 100 ms. Use **F8** antes de trocar de janela.

<details>
<summary>Onde ficam minhas macros?</summary>

As macros que você salvar, as preferências e o histórico ficam no seu PC, em `%LOCALAPPDATA%\Motio\perfil.xml`. A gravação captura cliques e teclas na janela escolhida. Pause antes de digitar senhas.

</details>

<details>
<summary>Quero compilar o MOTIO</summary>

O projeto usa C# e WPF no Windows, com o compilador do .NET Framework 4.x. Na pasta do projeto, execute no PowerShell

```powershell
.\build.cmd
.\build.cmd test
```

O aplicativo fica em `bin\Motio.exe`. A [folha de poses](Assets/Mia.png) e as [animações da Mia](UI/Mascot.cs) também estão no projeto.

</details>

<p align="center"><sub>Um projeto pessoal sem fins lucrativos. Use apenas onde a automação for permitida.</sub></p>
