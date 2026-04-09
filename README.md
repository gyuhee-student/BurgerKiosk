# (C# 코딩) 버거 주문 키오스크

## 개요
- C# 프로그래밍 학습
- 1줄 소개: 버거와 추가 옵션(사이드)을 선택하여 주문할 수 있는 키오스크 프로그램
- 사용한 플랫폼:
  - C#, .NET Windows Forms, Visual Studio, GitHub
- 사용한 컨트롤:
  - RadioButton, CheckBox, GroupBox, PictureBox, ListBox, Label, Button
- 사용한 기술과 구현한 기능:
  - Visual Studio를 이용하여 UI 디자인
  - RadioButton을 이용한 단일 메뉴 선택 (햄버거 / 불고기버거 / 치킨버거)
  - CheckBox를 이용한 다중 추가 옵션 선택 (감자튀김, 콜라, 치즈 추가, 소스 추가)
  - ListBox를 이용한 주문 내역 표시 및 총 금액 계산

## 실행 화면

### 과제1 - 기본 UI 배치 및 기능 구현

- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-1.png)

- 구현한 내용 (위 그림 참조)
  - UI 구성 : GroupBox 3개(메뉴 선택, 추가 옵션, 주문 내역)로 영역을 나눔
  - RadioButton 3개(햄버거, 불고기버거, 치킨버거)와 PictureBox로 메뉴 선택 구현
  - CheckBox 4개(감자튀김, 콜라, 치즈 추가, 소스 추가)로 추가 옵션 선택 구현
  - 주문하기 버튼 클릭 시 ListBox에 주문 내역과 총 금액을 Label에 표시
  - 초기화 버튼 클릭 시 모든 선택 항목과 주문 내역을 초기 상태로 리셋

### 과제2 - 에러 메시지 화면 표시

- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-2.png)

- 구현한 내용 (위 그림 참조)
  - 에러 표시 방식 개선 : MessageBox 대신 Label을 사용하여 화면 안에 에러 메시지 표시
  - 버거 메뉴를 선택하지 않고 주문하기 버튼을 누르면 "메뉴를 선택하세요." 메시지 표시
  - 정상 주문 시 에러 메시지가 자동으로 사라지도록 처리

### 과제3 - 키보드로 주문 가능하게

- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-3.png)

- 구현한 내용 (위 그림 참조)
  - Tab 키 : GroupBox 사이를 순서대로 이동
  - 방향키 : RadioButton과 CheckBox 항목 사이를 이동
  - 스페이스바 : CheckBox 항목 선택 및 해제
  - Enter 키 : 주문하기 버튼 동작 (AcceptButton 설정)
  - 마우스 없이 키보드만으로 전체 주문 과정을 완료할 수 있도록 포커스 흐름 정리

### 과제4 - 선택 즉시 표시정보 갱신

- 코드의 실행 스크린샷과 구현 내용 설명

![실행화면](img/screenshot-4.png)

- 구현한 내용 (위 그림 참조)
  - RadioButton의 CheckedChanged 이벤트 : 버거 선택 즉시 ListBox에 메뉴명과 가격 표시
  - CheckBox의 CheckedChanged 이벤트 : 추가 옵션 선택/해제 즉시 ListBox와 총 금액 갱신
  - 총 금액 Label : 항목 변경될 때마다 실시간으로 합계 금액 업데이트
  - 예시) 햄버거 5,000원 / 콜라 2,500원 → 총 금액 : 7,500원

## 배운 내용
- RadioButton의 Checked 속성과 CheckedChanged 이벤트를 활용하여 단일 선택 메뉴를 구현하는 방법을 배웠다.
- CheckBox를 여러 개 사용하여 다중 선택이 가능한 옵션 구조를 만드는 방법을 익혔다.
- GroupBox로 관련 컨트롤을 묶으면 Tab 키 포커스 흐름 제어가 자연스럽게 이루어진다는 것을 배웠다.
- MessageBox 대신 Label로 에러 메시지를 표시하면 사용자 경험(UX)이 더 자연스럽다는 것을 체감했다.
- 이벤트 핸들러를 공유하여 여러 컨트롤의 변경을 하나의 메서드로 처리하는 방법을 익혔다.
