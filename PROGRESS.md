# 프로젝트 진행 현황

## 목적

현재 Unity 콘텐츠의 진행 중인 작업과 구현 스크립트를 정리하여 프로젝트 진행 상황을 파악한다. 완료한 작업의 이력은 `work-logs/` 디렉터리가 담당한다.

## 현재 진행 중인 작업

<!--
작업마다 아래 형식을 반복한다.
상태: 진행 중 / 사용자 결정 대기 / 사용자 작업 대기 / 사용자 확인 대기 / 중단
진행 중인 작업이 없으면 '- 없음.'으로 작성한다.

- 작업: 플레이어 키보드 조작 구현
- 상태: 사용자 확인 대기
- 작업 문서: [작업 기록](work-logs/YYYY-MM-DD-NN-작업명.md)
-->

- 없음.

## 작업 이력

<!--
작업 이력은 이 문서에 나열하지 않는다. 같은  목록이 두 곳에 있으면 어긋나기 때문이다.
-->
- 완료된 작업의 이력은 `work-logs/`에서 `TEMPLATE.md`와 위 「현재 진행 중인 작업」에 연결된 문서를 제외한 작업 문서로 확인한다.
- 각 작업의 완료 여부와 완료일은 문서 상단의 `상태`에서 확인하고, 진행 및 사용자 확인 결과는 `진행 현황`과 `사용자 작업`에서 확인한다.


## 구현 스크립트

<!--
직접 구현한 C# 파일을 아래 형식으로 기록한다.
파일 경로는 프로젝트 루트 기준의 링크로 작성하고, 역할은 핵심 책임을 한 문장으로 요약한다.
아래 파일은 형식 예시이며, 실제 목록에는 존재하는 파일만 등록한다.

| 파일 | 역할 |
|---|---|
| [Assets/Editor/WhiteCubeGalleryBuilder.cs](Assets/Editor/WhiteCubeGalleryBuilder.cs) | 화이트 큐브 전시공간의 씬, 머티리얼, 조명과 프리뷰를 생성한다. |
| [Assets/Scripts/CarController.cs](Assets/Scripts/CarController.cs) | 플레이어의 가속·제동·조향을 처리한다. |
-->

| 파일 | 역할 |
|---|---|
| [Assets/Scripts/Note.cs](Assets/Scripts/Note.cs) | 음악 시각에 따른 노트 위치와 레인별 Sprite를 관리한다. |
| [Assets/Scripts/NoteSpawner.cs](Assets/Scripts/NoteSpawner.cs) | JSON 채보를 읽어 음악에 맞춰 노트를 생성하고 판정 관리자에 등록한다. |
| [Assets/Scripts/ReceptorInput.cs](Assets/Scripts/ReceptorInput.cs) | 저장된 5키 프리셋에 맞춰 판정 틀을 반응시키고 단발 판정을 요청한다. |
| [Assets/Scripts/JudgementManager.cs](Assets/Scripts/JudgementManager.cs) | 노트 판정·삭제·점수 전달과 Perfect·Good 타격 이펙트 생성을 담당한다. |
| [Assets/Scripts/ScoreManager.cs](Assets/Scripts/ScoreManager.cs) | 판정 통계와 HUD를 관리하고 마지막 판정 이후 결과 화면을 연다. |
| [Assets/Scripts/HitEffect.cs](Assets/Scripts/HitEffect.cs) | 판정별 빛·불꽃의 확대·색상·페이드와 수명 종료 삭제를 담당한다. |
| [Assets/Scripts/ResultScreen.cs](Assets/Scripts/ResultScreen.cs) | 최종 등급·통계를 표시하고 다시하기 버튼으로 현재 씬을 불러온다. |
| [Assets/Scripts/MusicManager.cs](Assets/Scripts/MusicManager.cs) | DSP 시간 기준으로 음악을 예약·일시정지·재개·정지하고 현재 음악 위치를 제공한다. |
| [Assets/Scripts/PauseMenu.cs](Assets/Scripts/PauseMenu.cs) | ESC, 일시정지 메뉴와 키 프리셋 설정 화면을 제어한다. |
| [Assets/Scripts/ChartData.cs](Assets/Scripts/ChartData.cs) | 곡 제목·BPM·노트 배열을 읽는 채보 데이터 형식이다. |
| [Assets/Scripts/NoteData.cs](Assets/Scripts/NoteData.cs) | 채보의 개별 노트에 필요한 박자와 레인을 저장한다. |

