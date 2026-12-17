# Prompt + Código - Jogo 3D de Agricultura

Repositório com o **prompt completo** e **scripts iniciais** em C# (Unity) para um jogo 3D de agricultura.

## Conteúdo

### Prompt
- `PROMPT.md` → Descrição completa do jogo (conceito, movimento e funções especiais)

### Scripts (Unity C#)
| Arquivo | Função |
|---------|--------|
| `Scripts/PlayerController.cs` | Movimento em 3ª pessoa (caminhar, correr, pular, stamina, montar) |
| `Scripts/FarmingSystem.cs` | Sistema de agricultura + ferramentas especiais (Enxada Mágica, Chuva Localizada, Sementes Especiais) |
| `Scripts/SeasonManager.cs` | Estações do ano + clima dinâmico (chuva, neve, tempestade) |

## Como usar

1. Crie um novo projeto no **Unity** (recomendado 2022.3 LTS ou superior)
2. Importe os scripts da pasta `Scripts/`
3. Adicione o `PlayerController` em um GameObject com `CharacterController`
4. Adicione o `FarmingSystem` e o `SeasonManager` em um objeto vazio na cena
5. Configure as referências no Inspector

## Controles padrão

- **WASD** → Mover
- **Shift** → Correr (gasta stamina)
- **Espaço** → Pular
- **1 a 5** → Trocar ferramentas
- **Botão esquerdo do mouse** → Usar ferramenta

---

Feito com ❤️ para prototipagem rápida.