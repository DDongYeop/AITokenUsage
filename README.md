# AI 사용량 작업 표시줄 위젯 (AITokenUsage)

Windows 11 작업 표시줄 안에 **Claude · Codex · Gemini CLI · GitHub Copilot · Antigravity CLI**의 구독 사용량(5시간·주간·일간·월간 한도 %)을 2줄 미니바로 보여 주는 작은 WPF 위젯입니다. 한 번에 AI 하나를 보여 주고 몇 초마다 다음 AI로 넘깁니다.

<p align="center">
  <img src="docs/images/widget.png" alt="작업 표시줄에 붙은 위젯: Claude의 5시간 한도 44%와 주간 한도 82%, 각 한도가 초기화될 때까지 남은 시간" width="234">
  &nbsp;&nbsp;
  <img src="docs/images/detail-card.png" alt="위젯에 마우스를 올리면 나오는 상세 카드: 한도별 사용량 바와 초기화 시각, 플랜, 마지막 갱신" width="391">
</p>

왼쪽이 작업 표시줄 위젯, 오른쪽이 마우스를 올리면 나오는 상세 카드입니다(위젯 이미지는 투명한 배경을 어두운 작업 표시줄 색으로 채운 것입니다).

## 기능

- **작업 표시줄 위젯**: 176×40 DIP, "초기화까지 남은 시간"을 켜면 218×40 DIP. 배경은 투명합니다. 작업 표시줄의 자식 창으로 붙고, 실패하면 작업 표시줄이 소유하는 창(overlay)으로 대신 표시합니다.
- **2줄 미니바**: AI마다 표시할 두 한도를 고를 수 있습니다(예: Claude 5시간 세션 / 주간, Codex 5시간 / 주간, Gemini Pro / Flash, Copilot 월간 / 리셋 날짜). 75% 이상은 주황, 90% 이상은 빨강(공급자가 등급을 주면 그 값)입니다.
- **남은 리셋권**은 Windows와 macOS의 **설정 → AI 연결 → 1줄 표시 / 2줄 표시**에서 계정별로 선택합니다. Claude 또는 Codex의 최신 조회에서 잔여 수량을 제공하면 위젯에 0개를 포함한 실제 수량이 표시됩니다. 상세 카드(Windows는 마우스 올리기, macOS는 메뉴 막대 클릭)에는 위젯의 두 줄 설정과 관계없이 조회된 리셋권 수량과 각 권의 이름·현지 만료 날짜·시각을 표시합니다. 만료일 미확인, 명시된 무기한, 상세 정보가 없는 수량을 구분합니다. 조회에 실패하거나 수량이 누락되면 선택은 유지하고 위젯은 기존 한도 대체 표시를 따릅니다. 리셋권은 조회 전용입니다.
- **초기화까지 남은 시간**: 각 줄의 % 오른쪽에 한도가 초기화될 때까지 남은 시간을 `4h12m`, `2d3h`처럼 짧게 보여 줍니다. **설정 → 위젯 표시 → 초기화까지 남은 시간**에서 끄면 위젯 폭이 176 DIP로 줄어듭니다.
- **PC 사용량(CPU·메모리)**: PC 전체 CPU·메모리 사용률을 2초마다 보여 줍니다. **설정 → 위젯 표시 → PC 사용량**에서 끄기(기본) / 전환 패널(AI들 뒤에 PC 패널 추가) / 위젯 옆에 항상(위젯이 64 DIP 넓어짐) / 상세 카드·툴팁에만 중 고릅니다.
- **위젯 글꼴**은 **설정 → 위젯 표시 → 위젯 글꼴**에서 고릅니다. Windows에 설치된 글꼴을 선택하면 작업 표시줄 위젯과 옆의 CPU·메모리 표시에 바로 적용됩니다. **자동 (기본 글꼴)**을 선택하거나 저장된 글꼴이 PC에 없으면 기본 글꼴로 표시합니다.
- **자동 전환**: 2–60초 간격(기본 5초), 220ms 슬라이드. 왼쪽 클릭·휠로 수동 전환, 마우스를 올리면 멈춤. 연결 안 된 AI는 건너뛸 수 있습니다.
- **상세 카드**: 위젯에 마우스를 0.4초 올리면 한도별 넓은 바, 리셋 시각(`3시간 12분 후 · 오늘 15:50`), 플랜, Claude 추가 사용량, 마지막 갱신·재시도 시각을 보여 줍니다. 필요 없으면 **설정 → 위젯 표시 → 마우스를 올리면 상세 카드 표시**를 꺼서 끌 수 있습니다.
- **설정 창**: 바꾸면 바로 적용·저장됩니다. 페이지는 다섯 가지입니다.
  - **AI 연결**: AI별 연결 상태와 단계별 안내, 위젯에 표시할지 여부, 순서, 1줄·2줄에 보여 줄 한도.
  - **위젯 표시**: 모니터, 위치(작업 표시줄 왼쪽 끝 / 시작 버튼 왼쪽 / 알림 영역 왼쪽), 사용한 %·남은 %, 초기화까지 남은 시간, 마우스를 올리면 상세 카드 표시, PC 사용량(CPU·메모리), 글자색(자동 / 밝게 / 어둡게), 글자 굵기, 위젯 글자 부드럽게 표시.
    - **글자 굵기**에서 **기본**을 고르면 기존처럼 이름과 퍼센트가 강조됩니다. **보통**은 이름·퍼센트·상태 표시점까지 모두 보통 굵기로, **굵게**는 라벨·초기화 시간까지 모두 굵게 표시합니다. 회전하는 PC 패널과 고정 CPU·RAM 열에도 즉시 적용되며 다음 실행에도 유지됩니다.
    - **위젯 글자 부드럽게 표시**는 기본적으로 꺼져 있습니다. 켜면 Windows 작업 표시줄 위젯에 WPF의 Display 간격과 Grayscale 렌더링을 적용합니다.
  - **자동 전환**: 여러 AI 자동으로 넘기기, 전환 간격, 마우스 올리면 멈춤, 연결 안 된 AI 건너뛰기.
  - **일반**: 언어(자동 / 한국어 / English), 새로고침 간격(2/5/10/15분), Windows 시작 시 자동 실행, 트레이 아이콘 표시.
  - **정보**: 버전, 비공식 API 안내, 로그 폴더 열기, 설정 파일 위치.

  <img src="docs/images/settings-widget.png" alt="설정 창의 위젯 표시 페이지: 모니터, 위치, 수치, 초기화까지 남은 시간, 마우스를 올리면 상세 카드 표시, PC 사용량, 글자색" width="640">

- **AI 아이콘 스타일**: Windows와 macOS 모두 **설정 → 위젯 표시**에서 고릅니다. **클래식**은 기존 도형을 쓰는 기본값입니다. **서비스**는 이 기기에 설치된 해당 앱에서 아이콘을 읽습니다. **사용자 지정**은 AI 또는 추가 계정별로 로컬 이미지를 선택하거나 삭제할 수 있습니다. PNG, JPG/JPEG, BMP, GIF, WebP, ICO를 지원하며 GIF는 첫 프레임을 사용합니다. Windows에서 WebP를 읽을 때는 시스템에 설치된 WebP 코덱을 사용합니다. 앱 아이콘이나 지정한 이미지가 없으면 클래식 도형이 표시됩니다. 변경 사항은 위젯, 상세 카드, AI 연결 목록에 바로 적용됩니다.
- **트레이 아이콘**: 현재 AI의 1줄 값을 숫자로 그립니다(PC 패널이 현재 표시 중이면 CPU %). 왼쪽 클릭은 설정 창, 오른쪽 클릭은 `설정…` · `지금 새로고침` · `자동 전환 일시정지` · `종료`.
- **견고함**: 마지막 정상 값을 캐시해 시작 즉시 보여 주고, 조회가 실패하면 흐리게 표시합니다. 요청 제한(429)이면 지수 백오프로 기다립니다.

## 요구 사항

- Windows 11 24H2 또는 25H2, x64, **가로(아래쪽) 작업 표시줄**
- 설치 프로그램으로 설치하면 .NET을 따로 설치할 필요가 없습니다(런타임 포함).
- 직접 빌드: .NET 10 SDK, [Inno Setup 6](https://jrsoftware.org/isinfo.php)
- 보려는 AI 도구에 로그인해 두어야 합니다. 설치·로그인 방법은 아래 [AI 연결 방법](#ai-연결-방법)을 보세요.

관리자 권한은 필요 없습니다.

## 설치

1. GitHub Releases 또는 직접 빌드한 `AITokenUsage-Setup-<버전>.exe`를 실행합니다.
2. SmartScreen 경고가 나오면 **추가 정보 → 실행**을 누릅니다(서명되지 않은 프로그램이라 나오는 경고입니다).
3. 설치 마법사는 한국어·영어를 지원하고 Windows 언어에 맞춰 자동 선택합니다. "Windows 시작 시 자동 실행"과 바탕화면 아이콘은 선택 항목이며 기본은 꺼져 있습니다.

관리자 권한은 필요 없고, 기본 설치 위치는 `%LOCALAPPDATA%\Programs\AITokenUsage`입니다. 제거는 **설정 → 앱**에서 하며, 제거할 때 설정과 캐시도 지울지 묻습니다. AI CLI의 로그인 파일은 건드리지 않습니다.

## macOS (메뉴 막대 앱)

macOS 13 이상에서는 같은 기능을 **메뉴 막대 앱**으로 씁니다. 화면 구성은 Windows 앱과 같습니다.

- **메뉴 막대 위젯**: 작업 표시줄 위젯과 같은 모양입니다. AI 아이콘과 이름, 2줄 미니바(한도 · 바 · % · 초기화까지 남은 시간)가 나오고 몇 초마다 다음 AI로 넘어갑니다. 바는 AI 색이고 75% 이상은 주황, 90% 이상은 빨강입니다.
- **클릭하면**: Windows에서 마우스를 올리면 나오는 상세 카드(‹ ›로 AI 전환)와 트레이 메뉴(`설정…` · `지금 새로고침` · `자동 전환 일시정지` · `종료`)가 열립니다.
- 메뉴 막대 글꼴은 **설정 → 위젯 표시 → 메뉴 막대 글꼴**에서 선택합니다. 시스템 기본값으로 되돌릴 수도 있습니다.
- **설정 창**: Windows와 같은 페이지 구성입니다(AI 연결 · 위젯 표시 · 자동 전환 · 일반 · 정보). AI 연결 페이지에는 위젯 표시 여부, 단계별 연결 안내([복사] · [터미널에서 로그인] · [다시 확인]), 1줄·2줄 한도, 순서 바꾸기, Copilot GitHub 로그인이 있습니다. 위젯 표시에서 메뉴 막대 글자 굵기(기본 / 보통 / 굵게)를 고를 수 있습니다. 모니터·위치·글자색·PC 사용량·트레이 아이콘처럼 Windows 작업 표시줄에만 해당하는 항목은 없습니다.
- **Claude**: macOS의 Claude Code는 로그인을 키체인(`Claude Code-credentials`)에 저장합니다. 처음 조회할 때 macOS가 키체인 접근을 물으면 **항상 허용**을 누르세요.
- **Codex·Gemini**: Windows와 같이 `~/.codex`, `~/.gemini`의 로그인을 읽습니다. Finder에서 실행해도 Homebrew·npm·nvm 경로에서 `codex`, `gemini`, `gh`를 찾습니다.
- **Copilot**: 설정 → AI 연결의 **GitHub 로그인**(기기 코드), 또는 `gh auth login`.
- **아직 없는 것**: 여러 계정 추가, PC 사용량(CPU·메모리). 이 둘은 Windows 전용입니다.

### 빌드와 실행

필요한 것: .NET 10 SDK, Xcode 명령줄 도구(`xcode-select --install`).

```bash
tools/build-mac-app.sh          # 이 Mac의 아키텍처 (Apple Silicon이면 arm64)
tools/build-mac-app.sh x64      # Intel Mac용
open dist/mac/AITokenUsage.app
```

`dist/mac/AITokenUsage.app`과 배포용 zip이 만들어집니다. 키체인에 **Developer ID Application** 인증서가 있으면 그 인증서로 서명하고, 공증 프로필도 있으면 공증까지 해서 다른 Mac에서도 경고 없이 열립니다(아래 "배포용 서명과 공증"). 인증서가 없으면 ad-hoc 서명만 되어 다른 Mac에서 처음 열 때 경고가 나옵니다. macOS 15 이상은 **시스템 설정 → 개인정보 보호 및 보안 → 그래도 열기**, macOS 13·14는 **우클릭 → 열기**로 엽니다(또는 `xattr -dr com.apple.quarantine AITokenUsage.app`). 응용 프로그램 폴더로 옮겨 두면 **로그인 시 자동 실행**을 켤 수 있습니다.

- 구조: Swift 메뉴 막대 앱(`mac/`)이 앱 안에 들어 있는 .NET 에이전트(`src/AITokenUsage.Agent`)를 실행합니다. 에이전트는 Windows 앱과 같은 `AITokenUsage.Core`로 사용량을 조회해 JSON 줄로 넘깁니다.

### 배포용 서명과 공증 (Apple Developer Program)

한 번만 준비합니다.

1. **Developer ID Application 인증서**: Xcode → Settings → Accounts → 팀 선택 → Manage Certificates → `+` → **Developer ID Application**. (또는 developer.apple.com → Certificates에서 만들어 내려받은 `.cer`을 더블클릭해 키체인에 넣습니다.) `security find-identity -v -p codesigning`에 `Developer ID Application: …`이 보이면 됩니다.
2. **공증 자격 증명**: appleid.apple.com → 로그인 및 보안 → 앱 암호에서 암호를 만든 뒤, 터미널에서 한 번 실행합니다. 암호는 키체인에 저장됩니다.

   ```bash
   xcrun notarytool store-credentials AITokenUsage --apple-id <Apple ID 이메일> --team-id <팀 ID>
   ```

이후에는 `tools/build-mac-app.sh`만 실행하면 Developer ID 서명(Hardened Runtime) → 공증 → 티켓 스테이플 → zip까지 자동으로 합니다. 공증은 보통 몇 분 걸립니다.

- 다른 프로필 이름: `NOTARY_PROFILE=이름 tools/build-mac-app.sh`
- 인증서를 직접 지정(예: 개발용 인증서로 Hardened Runtime만 시험): `SIGN_IDENTITY="Apple Development" tools/build-mac-app.sh`
- .NET 에이전트에 필요한 Hardened Runtime 예외(JIT 등)는 `mac/agent.entitlements`에 있습니다.
- 터미널에서 바로 확인: `dist/mac/AITokenUsage.app/Contents/Resources/agent/aitokenusage-agent --once`
- 저장 위치: 설정·캐시는 `~/Library/Application Support/AITokenUsage`, 로그는 `~/Library/Logs/AITokenUsage`.

Windows의 **설정 → 위젯 표시 → 마우스를 올리면 현재 AI 새로고침**을 켜면 작업 표시줄 위젯에 포인터가 들어갈 때 현재 AI를 바로 조회합니다. 상세 카드 표시를 꺼도 동작합니다. 조회 중이거나, 마지막 조회 후 서비스별 최소 간격(1~5분)이 지나지 않았거나, 서비스가 재시도를 제한한 동안에는 추가 요청을 보내지 않습니다. 기본값은 꺼짐입니다.

## AI 연결 방법

**설정 → AI 연결** 페이지에서 AI마다 연결 상태를 볼 수 있습니다. 연결되지 않은 AI는 카드에 단계별 안내가 나오고, 명령은 [복사]로 복사하거나 [터미널에서 로그인]으로 바로 실행할 수 있습니다. 로그인하면 자동으로 인식됩니다(바로 확인하려면 [다시 확인]).

Windows에서 **설정 → AI 연결**의 AI 카드를 펼치면 **별명**을 입력할 수 있습니다. Enter를 누르거나 입력란을 벗어나면 위젯, 상세 카드, 트레이 툴팁에 적용됩니다. 기본 계정과 추가 계정에 각각 다른 별명을 지정할 수 있습니다. 설정 카드에는 원래 AI 이름과 계정 정보가 계속 표시되며, 별명을 지우면 기본 표시로 돌아갑니다.

<img src="docs/images/settings-connections.png" alt="설정 창의 AI 연결 페이지: 설치되지 않은 Claude·Codex·Gemini 카드에 설치와 로그인 4단계 안내가 펼쳐진 모습" width="520">

| AI | 설치 | 로그인 |
|---|---|---|
| Claude | `npm install -g @anthropic-ai/claude-code` | `claude` 실행 후 `/login` (Pro/Max/Team/Enterprise 구독) |
| Codex | `npm install -g @openai/codex` | `codex login` (ChatGPT 계정) |
| Gemini | `npm install -g @google/gemini-cli` | `gemini` 실행 후 "Login with Google" 선택 (Workspace Code Assist 계정) |
| Copilot | 별도 설치 없음 | 설정 창의 **GitHub 로그인**(기기 코드), 또는 `gh auth login` · Copilot CLI · VS Code 계열 Copilot |
| Antigravity | [Antigravity CLI](https://antigravity.google/docs/cli) 1.1.11 이상 | `agy` 실행 후 Google 계정으로 로그인 |

Antigravity는 기본으로 Gemini 모델의 5시간·주간 한도를 표시합니다. **설정 → AI 연결 → Antigravity**에서 계정에 제공되는 다른 모델 그룹의 한도도 선택할 수 있습니다. 터미널에서 같은 값을 확인하려면 `agy --disable-slash-commands=false -p /usage --output-format json`을 실행하세요. CLI 1.5.12의 사용량 응답에는 구독 플랜명이 없어 위젯에는 한도만 표시됩니다.

Claude·Codex·Gemini 설치에는 Node.js가 필요합니다: `winget install OpenJS.NodeJS.LTS`

## 여러 계정

회사·개인처럼 Claude나 Codex 계정을 하나 더 보여 줄 수 있습니다.

- **추가**: **설정 → AI 연결** 아래의 [Claude 계정 추가] 또는 [Codex 계정 추가]를 누르면 터미널이 열립니다. 터미널에서 로그인을 마치면 자동으로 추가되고, 앱을 다시 시작하면 위젯에 나타납니다. 버튼을 쓰려면 Claude Code(`claude`) 또는 Codex CLI(`codex`)가 설치되어 있어야 합니다.
- **이 앱 전용 로그인**: 추가한 계정은 앱 폴더(`%LOCALAPPDATA%\AITokenUsage\accounts\`)에 따로 로그인하므로 PC의 기본 CLI 로그인(`~/.claude`, `~/.codex`)은 바뀌지 않습니다.
- **팀·개인 표시**: 같은 AI가 둘 이상 켜져 있으면 별명이 없는 계정은 요금제에 따라 `Claude · 팀`, `Claude · 개인`처럼 표시합니다(위젯에는 `팀`/`개인`만). 요금제를 알 수 없으면 `#2`처럼 번호를 붙입니다.
- 로그인 중에 취소해도 터미널은 열려 있어요. 터미널 창을 닫아 주세요.
- **다시 로그인·삭제**: 추가한 계정 카드의 [다시 로그인]으로 로그인을 새로 하고, 펼친 영역의 [계정 삭제]로 지웁니다. 삭제하면 앱이 다시 시작되고, 저장된 로그인은 다음 시작 때 정리됩니다.
- **주의**
  - Claude 추가 계정의 토큰은 Claude Code가 갱신합니다. 만료 5분 전부터 앱이 그 계정 폴더로 Claude Code(`claude mcp get`)를 창 없이 잠깐 실행하고, Claude Code가 갱신해 저장한 로그인을 읽기만 합니다. 그래서 `claude`가 설치되어 있어야 합니다. 이 명령은 Claude 사용량을 쓰지 않습니다.
  - 이 방식은 Claude Code의 내부 동작에 기대므로, Claude Code가 바뀌면 갱신이 멈춰 카드에 "다시 로그인"이 나올 수 있습니다. 추가 계정에서 다시 로그인해도 기본 계정의 로그인은 유지됩니다.
  - Claude 추가 계정의 로그인 파일(`.credentials.json`)은 Claude Code가 앱 폴더의 계정 폴더에 저장합니다. Claude Code의 기본 로그인(`~/.claude/.credentials.json`)과 같은 방식(암호화하지 않은 파일, 사용자 프로필 안)입니다.
  - 1.3.0에서 추가한 Claude 계정은 업데이트한 뒤 카드의 [다시 로그인]으로 한 번 다시 로그인해야 합니다.
  - 앱을 오래 꺼 두어 갱신 토큰이 만료되면(계정에 따라 약 2주 또는 하루) 다시 로그인해야 합니다.
  - Codex 추가 계정도 Codex CLI가 직접 갱신합니다. 오래된 토큰을 새로 받으려면 `codex`가 설치되어 있어야 합니다.

## 언어

**설정 → 일반 → 언어**에서 자동(Windows 설정) / 한국어 / English를 고릅니다. 바꾼 뒤에는 앱을 다시 시작해야 적용되며, 같은 페이지의 [지금 다시 시작]으로 바로 다시 시작할 수 있습니다.

## 직접 빌드

개발용 빌드와 실행은 저장소 루트에서:

```powershell
dotnet build AITokenUsage.sln
dotnet test AITokenUsage.sln
dotnet run --project src/AITokenUsage
```

창 없이 시작해 작업 표시줄에 위젯이, 알림 영역에 트레이 아이콘이 나타납니다. 이미 실행 중일 때 다시 실행하면 새로 뜨지 않고 설정 창을 엽니다.

설치 프로그램은 Inno Setup으로 만듭니다.

```powershell
winget install JRSoftware.InnoSetup
powershell -ExecutionPolicy Bypass -File tools\Build-Installer.ps1
```

이 스크립트는 테스트를 돌리고, 런타임을 포함한 self-contained 배포본(`artifacts\publish`)을 만든 뒤, `artifacts\installer\AITokenUsage-Setup-<버전>.exe`를 만듭니다. 테스트를 건너뛰려면 `-SkipTests`를 붙입니다. 버전은 `Directory.Build.props`의 `<Version>` 한 곳에서 관리합니다.

앱 아이콘을 다시 만들려면:

```powershell
powershell -NoProfile -ExecutionPolicy Bypass -File tools/New-AppIcon.ps1
```

## 데이터 출처

| AI | 읽는 자격 증명 (읽기 전용) | 호출하는 곳 |
|---|---|---|
| Claude | 폴더 안의 `.credentials.json`. 폴더는 `CLAUDE_SECURESTORAGE_CONFIG_DIR`가 정의돼 있으면 그 값(빈 값이면 `%USERPROFILE%\.claude`), 없으면 `CLAUDE_CONFIG_DIR`, 둘 다 없으면 `%USERPROFILE%\.claude` | `GET https://api.anthropic.com/api/oauth/usage` |
| Codex | `%USERPROFILE%\.codex\auth.json` (`CODEX_HOME`) | `GET https://chatgpt.com/backend-api/wham/usage`, 토큰이 오래되면 `codex app-server`(15분에 1회), 마지막 대체로 `sessions\**\rollout-*.jsonl` 로그 |
| Gemini | `%USERPROFILE%\.gemini\oauth_creds.json` 또는 Windows 자격 증명 관리자 `gemini-cli-oauth/main-account` | `POST https://cloudcode-pa.googleapis.com/v1internal:loadCodeAssist`, `…:retrieveUserQuota` |
| Copilot | 앱의 GitHub 로그인 토큰, `COPILOT_GITHUB_TOKEN`/`GH_TOKEN`/`GITHUB_TOKEN`, `gh auth token`, 자격 증명 관리자 `copilot-cli*`, `%LOCALAPPDATA%\github-copilot\apps.json`·`hosts.json` | `GET https://api.github.com/copilot_internal/user` |
| Antigravity | 설치된 CLI가 현재 로그인을 사용 | `agy --disable-slash-commands=false -p /usage --output-format json` |

### 비공식 API 주의

위 사용량 엔드포인트는 모두 **공개 문서가 없는 비공식 API**입니다. 각 CLI·IDE가 내부적으로 쓰는 것을 같은 방식으로 호출할 뿐이며, 예고 없이 바뀌거나 막힐 수 있습니다. 바뀌면 위젯은 "오류"와 마지막 정상 값으로 버티고, 파서를 고쳐야 다시 정상 표시됩니다. Copilot의 GitHub 로그인은 Copilot GitHub App의 공개 클라이언트 ID로 기기 코드 흐름을 씁니다. 사용 여부는 각 서비스 약관을 확인하고 본인 판단으로 결정하세요.

Claude의 사용량 API는 Claude Code와 같은 요청 한도를 공유하므로, 새로고침 간격을 너무 짧게 하지 않는 것이 좋습니다(최소 2분, 기본 5분).

### Gemini OAuth 클라이언트

Gemini 토큰을 갱신하려면 Gemini CLI의 Google OAuth 클라이언트가 필요합니다. 이 저장소에는 Google OAuth 클라이언트 ID·시크릿을 **포함하지 않습니다.** 앱은 실행할 때 PC에 설치된 gemini-cli(`%APPDATA%\npm\node_modules\@google\gemini-cli` 등의 번들·`oauth2.js`)에서 클라이언트 값을 찾아 메모리에서만 쓰며, 찾지 못하면 토큰 갱신을 하지 않습니다. 환경 변수 `GEMINI_OAUTH_CLIENT_ID`/`GEMINI_OAUTH_CLIENT_SECRET`를 둘 다 지정하면 그 값을 우선 씁니다. 이 값은 파일이나 로그에 남기지 않습니다.

## 보안과 개인정보

- CLI의 자격 증명 파일에는 **절대 쓰지 않습니다.** 다른 프로그램이 쓰는 중에도 공유 모드로 읽기만 합니다.
- Claude 기본 계정도 사용량 조회 시 로그인 만료까지 5분 이하가 남았거나 이미 만료되었으면, 위젯이 설치된 Claude Code의 `claude mcp get aitokenusage-renew`를 창 없이 실행합니다. 기존 프로필과 보안 저장소 설정을 유지하고 CLI가 저장한 로그인을 다시 읽습니다. 갱신이 되지 않으면 최소 2분 간격으로 다음 조회에서 재시도합니다. 로그아웃되었거나 갱신 토큰 자체가 만료된 경우에는 Claude Code에서 다시 로그인해야 합니다.
- Claude·Codex 토큰의 갱신은 CLI가 담당합니다. [여러 계정](#여러-계정)에서 추가한 계정은 해당 계정 폴더에서 CLI를 실행합니다. Gemini만 메모리 안에서 갱신하고 파일에 쓰지 않습니다.
- 추가한 Claude 계정의 로그인 파일은 Claude Code가 쓰고, 앱은 읽기만 합니다. 앱은 다시 로그인하거나 계정을 지울 때 그 계정 폴더를 통째로 옮기거나 지울 뿐입니다.
- 토큰, `Authorization` 헤더, API 응답 원문은 로그·캐시·오류 메시지에 남기지 않습니다.
- 앱이 직접 받은 Copilot 토큰은 DPAPI(현재 사용자)로 암호화해 저장하고, 설정 창의 [로그아웃]으로 지웁니다.

## 저장 위치

| 파일 | 내용 |
|---|---|
| `%APPDATA%\AITokenUsage\settings.json` | 설정 |
| `%LOCALAPPDATA%\AITokenUsage\cache.json` | 공급자별 마지막 정상 사용량(토큰 없음) |
| `%LOCALAPPDATA%\AITokenUsage\copilot-token.bin` | GitHub 로그인 토큰(DPAPI) |
| `%LOCALAPPDATA%\AITokenUsage\accounts\claude-<키>\` | 추가한 Claude 계정의 `CLAUDE_CONFIG_DIR`(로그인 파일은 Claude Code가 저장) |
| `%LOCALAPPDATA%\AITokenUsage\accounts\codex-<키>\` | 추가한 Codex 계정의 `CODEX_HOME` |
| `%LOCALAPPDATA%\AITokenUsage\login\` | 계정을 추가하는 동안만 쓰는 임시 폴더(시작할 때 정리) |
| `%LOCALAPPDATA%\AITokenUsage\logs\app.log` | 로그(1MB마다 교체, 3개 보존) |

## 알려진 한계

- **Codex, Gemini CLI, Copilot은 실제 계정으로 검증하지 못했습니다.** 개발 PC에는 Claude Code만 로그인돼 있어, 세 공급자는 조사 보고서의 실제 응답 형태로 만든 샘플 데이터 단위 테스트로만 확인했습니다. 실제 계정에서 "설치 안 됨"·"로그인 필요" 외의 표시가 이상하면 이슈로 알려 주세요.
- Gemini 개인 계정의 Code Assist 지원은 2026-06-18에 종료되었습니다. 개인 구독 한도는 **Antigravity** 항목에서 확인하세요. API 키 세션에는 구독 한도가 없습니다.
- **세로(왼쪽/오른쪽) 작업 표시줄은 지원하지 않습니다.** 이때와 작업 표시줄에 자리가 부족할 때는 위젯을 숨기고 트레이 아이콘만 남깁니다.
- 위젯은 모니터 한 개에만 표시합니다(설정에서 고를 수 있음).
- Copilot 언어 서버의 `auth.db`, Gemini의 암호화 파일 저장소(`gemini-credentials.json`)는 읽지 않습니다.
- 자식 창 임베딩은 Windows 빌드나 보안 프로그램에 따라 실패할 수 있습니다. 그때는 overlay 모드로 표시하고 10초마다 다시 붙기를 시도합니다.
- 이전 버전으로 되돌렸다가 다시 올리면 추가한 계정을 다시 로그인해야 할 수 있어요.

## 문제 해결

- **위젯이 안 보임**: 세로 작업 표시줄, 공간 부족, 전체 화면 앱, 작업 표시줄 자동 숨김일 수 있습니다. 트레이 아이콘 왼쪽 클릭으로 설정 창을 열어 위치·모니터를 바꿔 보세요.
- **값이 흐리게 보임**: 마지막 조회가 실패해 이전 값을 보여 주는 중입니다. 위젯에 마우스를 올려 상세 카드 아래쪽의 이유와 재시도 시각을 확인하세요(카드가 안 뜨면 **설정 → 위젯 표시**에서 "마우스를 올리면 상세 카드 표시"가 켜져 있는지 확인하세요).
- **로그**: `%LOCALAPPDATA%\AITokenUsage\logs\app.log`

## 라이선스

Copyright © 2026 [DDongYeop](https://github.com/DDongYeop)

[MIT 라이선스](LICENSE)로 배포합니다. 저작권 표시와 라이선스 문구를 남기면 자유롭게 사용·수정·재배포할 수 있습니다.
