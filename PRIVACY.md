# Política de privacidade do MOTIO

**Edição para a Microsoft Store · Versão 1.0 · 31 de dezembro de 2026**

Esta política descreve a edição do MOTIO preparada para a Microsoft Store. A versão portátil 0.1.0 distribuída no GitHub usa um arquivo XML local sem a proteção mencionada abaixo.

## O que o MOTIO acessa

O aplicativo usa os atalhos que você configura para iniciar, pausar e interromper ações. Ele consulta a posição do cursor quando você pede a captura de coordenadas e reconhece o botão ou a tecla que você escolhe nas telas de configuração.

Quando você inicia uma gravação no Macro Studio, o MOTIO registra, na janela escolhida, teclas, combinações, botões do mouse, coordenadas e intervalos entre ações. A gravação pode incluir o que você digita. Pause antes de preencher senhas, dados pessoais, financeiros ou de saúde. Ao trocar de janela, a gravação pausa. Use F8 para finalizar.

A reprodução envia comandos ao Windows. As teclas podem chegar ao aplicativo que estiver em primeiro plano e os cliques podem atingir a janela sob o cursor ou no ponto definido. Interrompa a automação antes de trocar de janela. Os aplicativos de destino podem processar e transmitir os dados que recebem conforme suas próprias práticas.

## Onde ficam os dados

O MOTIO funciona sem cadastro. Não inclui anúncios, análise de uso online nem envio de arquivos ao desenvolvedor. Não vende dados nem compartilha seu perfil com anunciantes. O MOTIO não controla os dados de instalação, diagnóstico ou compras que o Windows e a Microsoft Store possam tratar segundo a [declaração de privacidade da Microsoft](https://privacy.microsoft.com/pt-br/privacystatement).

A edição para a loja salva as preferências, os atalhos, as configurações de automação, as macros que você decide salvar e até 500 registros de histórico no perfil local do Windows. O histórico contém nome e tipo de automação, horário, duração, contagem de ações e resultado. Uma gravação ainda não salva fica na memória durante a sessão. Se você reproduzir uma macro, seu nome pode aparecer no histórico mesmo que a sequência não tenha sido salva.

O arquivo de perfil da edição da loja é protegido com a API de proteção de dados do Windows (DPAPI) vinculada ao usuário atual. Isso não impede o acesso de programas com as permissões da mesma conta. Evite usar dados confidenciais em nomes ou sequências.

## Como consultar e apagar

- Abra **Macro → Editar** para consultar ou excluir uma macro salva. Excluí-la preserva o histórico de execuções.
- Use **Histórico → Limpar histórico** para remover os registros.
- Em **Configurações**, altere atalhos e preferências. A inicialização com o Windows é opcional.
- Para remover o perfil inteiro, feche o MOTIO e use a opção de redefinir o aplicativo nas configurações do Windows, quando disponível, ou desinstale a edição da loja. Dados da versão portátil ficam separados.

Os dados locais são mantidos até você apagá-los ou redefinir o aplicativo. O histórico mais antigo é substituído ao atingir o limite de registros.

## Contato

Para dúvidas, use o [canal de suporte do MOTIO](https://github.com/leonnamon/Motio/issues). As publicações ali são abertas ao público. Não envie senhas, gravações, arquivos de perfil ou dados pessoais. A utilização do GitHub está sujeita à [política de privacidade do GitHub](https://docs.github.com/pt/site-policy/privacy-policies/github-general-privacy-statement).
