# 🖱️ Heartopia PC Camera Fix (by Lovel)

![Version](https://img.shields.io/badge/Version-2.5.0-blue)
![Platform](https://img.shields.io/badge/Platform-Windows%20PC-lightgrey)
![Framework](https://img.shields.io/badge/Framework-BepInEx%20IL2CPP-green)
![License](https://img.shields.io/badge/License-MIT-orange)

Um mod desenvolvido para **Heartopia** que corrige a movimentação nativa de câmera (feita para mobile). Este mod cria uma "esteira virtual" para o mouse, permitindo que você gire a câmera livremente em 360º, assim como em jogos nativos de PC (ex: Genshin Impact, GTA), sem precisar ficar segurando botões e arrastando a tela.

## ✨ Recursos
* **Giro 360º Livre:** Movimente a câmera livremente apenas movendo o mouse. Ative ou desative com a tecla `ALT`.
* **Bloqueio de UI (Segurança):** Enquanto a câmera está destravada (com o ALT), seus cliques esquerdos físicos são bloqueados pelo Windows. Isso evita que sua personagem ataque ou clique em menus sem querer durante o gameplay.
* **Smart Reset:** O cursor do mouse é centralizado automaticamente em background para não bater nas bordas do seu monitor.

---

## 📥 Download e Instalação (Para Jogadores)

Fizemos o processo ser o mais simples possível. Você não precisa instalar nada complexo, basta extrair e jogar!

1. Vá até a aba [**Releases**](../../releases) (no menu lateral direito) e baixe o arquivo `Heartopia_CameraFix_Pronto.zip`.
2. Abra a pasta principal onde o seu *Heartopia* está instalado no computador.
3. Extraia **todo o conteúdo** do `.zip` lá dentro (ele já vai colocar a pasta `BepInEx` e o mod nos lugares certos automaticamente).
4. Abra o jogo normalmente. Pressione a tecla **ALT** para alternar entre o cursor do mouse e a câmera livre 360º!

*(Nota: Na primeira vez que você abrir o jogo com o mod, ele pode demorar uns 2 minutinhos a mais para carregar numa tela preta. Isso é normal, o sistema está configurando a câmera!)*

---

## 🛠️ Para Desenvolvedores (Como contribuir)

Este projeto é de código aberto (MIT License) e toda ajuda é bem-vinda! A engine do jogo utiliza o *New Unity Input System* envelopado em uma arquitetura focada em mobile (`ScriptsRefactory.BaseService.Input.InputManager`).

A versão atual utiliza uma abordagem externa via Windows API (`user32.dll`) simulando eventos de `SendInput` e teletransporte de cursor (`SetCursorPos`), pois as tentativas de injetar via Harmony diretamente no `UnityEngine.Input` falharam devido à arquitetura do IL2CPP.

### 🐛 Known Issue (Problema Conhecido)
A câmera funciona de forma incrivelmente fluida e estável, **porém ocorre um pequeno travamento (stuttering) ocasional** quando:
1. O personagem anda, pula e gira a câmera simultaneamente.
2. A Unity sofre pequenos gargalos de renderização na Main Thread (ex: log de `[bake]SendBuildBakeData`), causando a perda de 1 frame necessário para o reset da "esteira" virtual.

**Buscamos Pull Requests para:**
* Encontrar os offsets corretos para um Hook nativo na classe controladora de câmera do jogo via Harmony (eliminando a necessidade da `user32.dll`).
* Qualquer otimização lógica que resolva o *stuttering* durante os movimentos simultâneos intensos.

---
**Desenvolvido por Stefhany Santos ([Lovel Studio](https://github.com/L0V3L))**
