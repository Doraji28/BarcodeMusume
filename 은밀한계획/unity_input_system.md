# Unity 새 Input System (`UnityEngine.InputSystem`) 핵심 키워드 정리

유니티의 신규 `Input System` 패키지에서 자주 사용되는 장치(Device), 컨트롤 상태(Control State), `InputAction`, 이벤트 및 시스템 유틸리티 키워드를 기능별로 정리한 레퍼런스입니다.

---

## 1. 네임스페이스

```csharp
using UnityEngine.InputSystem;
using UnityEngine.InputSystem.Controls; // 세부 컨트롤 타입(ButtonControl 등) 직접 참조 시
using UnityEngine.InputSystem.LowLevel; // 로우레벨 입력 이벤트/상태 제어 시
```

---

## 2. 장치(`InputDevice`) 접근 키워드

물리적 입력 장치에 직접 접근할 때 사용하는 정적 프로퍼티입니다.

| 키워드 / 프로퍼티 | 설명 | 예시 |
| :--- | :--- | :--- |
| **`current`** | 가장 최근에 입력을 발생시켰거나 현재 활성화된 대표 장치 1개 반환 (`null` 가능) | `Keyboard.current`, `Mouse.current`, `Touchscreen.current` |
| **`all`** | 현재 연결/활성화된 해당 장치 타입의 모든 인스턴스 컬렉션 (`ReadOnlyArray`) | `Keyboard.all`, `Gamepad.all`, `Touchscreen.all` |
| **`InputSystem.devices`** | 시스템에 등록된 전체 입력 장치 목록 조회 | `foreach (var dev in InputSystem.devices)` |

### 주요 장치 클래스 목록
* **`Keyboard`**: 키보드 (`Keyboard.current`)
* **`Mouse`**: 마우스 (`Mouse.current`)
* **`Touchscreen`**: 모바일/태블릿 터치스크린 (`Touchscreen.current`)
* **`Pointer`**: 마우스, 터치, 펜 등 포인터 계열 장치를 포괄하는 기본 클래스 (`Pointer.current`)
* **`Gamepad`**: 콘솔/PC 게임패드 (`Gamepad.current`)
* **`Pen`**: 스타일러스/태블릿 펜 (`Pen.current`)
* **`Joystick`**: 조이스틱 (`Joystick.current`)
* **`Accelerometer` / `Gyroscope` / `GravitySensor` / `AttitudeSensor`**: 모바일 센서 계열

> **주의사항:** 대상 장치가 없는 환경(예: PC 에디터에서 `Touchscreen.current`, 모바일에서 물리 `Keyboard.current`)에서는 `current`가 `null`이 되므로 반드시 `!= null` 체크가 필요합니다.

---

## 3. 입력 상태 및 값 읽기 키워드 (`InputControl` / `ButtonControl`)

키, 버튼, 터치, 축(Axis) 등의 현재 프레임 상태를 읽을 때 사용합니다.

| 키워드 / 메서드 | 반환 타입 | 설명 |
| :--- | :--- | :--- |
| **`wasPressedThisFrame`** | `bool` | 이번 프레임에 딱 새로 눌렸을 때 `true` (구 `GetKeyDown` / `GetMouseButtonDown`) |
| **`isPressed`** | `bool` | 현재 프레임에도 계속 눌려 있는 동안 `true` (구 `GetKey` / `GetMouseButton`) |
| **`wasReleasedThisFrame`** | `bool` | 이번 프레임에 버튼/키에서 손을 뗐을 때 `true` (구 `GetKeyUp` / `GetMouseButtonUp`) |
| **`ReadValue<T>()`** | `T` | 현재 입력 값 읽기 (`float`, `Vector2`, `Quaternion` 등) |
| **`ReadValueAsObject()`** | `object` | 제네릭 타입 없이 박싱된 값으로 읽기 |
| **`IsActuated()`** | `bool` | 데드존/임계값 이상으로 입력이 작동 중인지 여부 |

---

## 4. 장치별 세부 컨트롤 키워드

### 4.1 키보드 (`Keyboard.current`)
* **알파벳 키**: `aKey` ~ `zKey` (예: `Keyboard.current.aKey.wasPressedThisFrame`)
* **상단 숫자 키**: `digit0Key` ~ `digit9Key`
* **넘패드 키**: `numpad0Key` ~ `numpad9Key`, `numpadEnterKey`, `numpadPlusKey` 등
* **기능/제어 키**: `spaceKey`, `enterKey`, `escapeKey`, `tabKey`, `backspaceKey`, `deleteKey`
* **수정자 키**: `leftShiftKey`, `rightShiftKey`, `leftCtrlKey`, `rightCtrlKey`, `leftAltKey`, `rightAltKey`
* **방향 키**: `upArrowKey`, `downArrowKey`, `leftArrowKey`, `rightArrowKey`
* **펑션 키**: `f1Key` ~ `f12Key`
* **인덱서 / 열거형 접근**:
  * `Keyboard.current[Key.A]` (`Key` 열거형 사용)
  * `Keyboard.current["a"]` (컨트롤 경로 문자열 사용)
* **텍스트 입력 이벤트**: `Keyboard.current.onTextInput` (채팅/닉네임 등 문자 입력 수신)

### 4.2 마우스 (`Mouse.current`)
* **버튼**: `leftButton`, `rightButton`, `middleButton`, `forwardButton`, `backButton`
* **좌표 및 이동량**:
  * `position`: 화면 픽셀 좌표 (`Vector2Control`, `Mouse.current.position.ReadValue()`)
  * `delta`: 이전 프레임 대비 이동량 (`Vector2Control`, `Mouse.current.delta.ReadValue()`)
  * `scroll`: 마우스 휠 스크롤 값 (`Vector2Control`, `Mouse.current.scroll.ReadValue()`)
* **커서 이동 제어**: `Mouse.current.WarpCursorPosition(Vector2 position)`

### 4.3 터치스크린 (`Touchscreen.current`)
* **`primaryTouch`**: 주 터치(첫 번째 대표 터치) 정보 (`TouchControl`)
  * `primaryTouch.press`: 터치 눌림 버튼 컨트롤 (`wasPressedThisFrame`, `isPressed`, `wasReleasedThisFrame`)
  * `primaryTouch.position`: 터치 화면 좌표 (`ReadValue()`)
  * `primaryTouch.delta`: 터치 이동 변화량 (`ReadValue()`)
  * `primaryTouch.phase`: 현재 터치 단계 (`TouchPhase`: `Began`, `Moved`, `Stationary`, `Ended`, `Canceled`)
  * `primaryTouch.touchId`: 고유 터치 ID
  * `primaryTouch.tap` / `primaryTouch.tapCount`: 탭 감지 및 연속 탭 횟수
* **`touches`**: 멀티터치를 포함한 전체 터치 슬롯 컬렉션 (`ReadOnlyArray<TouchControl>`)

### 4.4 게임패드 (`Gamepad.current`)
* **페이스 버튼**: `buttonSouth` (A/✕), `buttonEast` (B/○), `buttonWest` (X/□), `buttonNorth` (Y/△)
* **방향패드(D-Pad)**: `dpad` (`.up`, `.down`, `.left`, `.right` 또는 `ReadValue<Vector2>()`)
* **아날로그 스틱**: `leftStick`, `rightStick` (`ReadValue<Vector2>()`, 클릭은 `leftStickButton`, `rightStickButton`)
* **숄더 및 트리거**: `leftShoulder`, `rightShoulder`, `leftTrigger`, `rightTrigger`
* **시스템 버튼**: `startButton`, `selectButton`
* **진동(햅틱)**: `SetMotorSpeeds(float lowFrequency, float highFrequency)`, `PauseHaptics()`, `ResumeHaptics()`, `ResetHaptics()`

---

## 5. `InputAction` 및 액션 맵 키워드

하드웨어 장치와 게임 로직을 분리하여 행동(Action) 단위로 입력을 처리할 때 사용합니다.

### 주요 클래스
* **`InputActionAsset`**: `.inputactions` 에셋 전체를 나타내는 컨테이너
* **`InputActionMap`**: 특정 상황별 액션 묶음 (예: `"Player"`, `"UI"`)
* **`InputAction`**: 개별 게임 행동 단위 (예: `"Jump"`, `"SwapParts"`)
* **`InputBinding`**: 특정 액션에 연결된 물리 장치 경로 정보 (예: `"<Keyboard>/a"`, `"<Touchscreen>/primaryTouch/press"`)

### `InputAction` 주요 메서드 및 프로퍼티
* **활성화 생명주기**:
  * `Enable()`: 액션 입력 수신 시작 (`OnEnable()`에서 호출)
  * `Disable()`: 액션 입력 수신 중지 (`OnDisable()`에서 호출)
  * `Dispose()`: 코드로 동적 생성한 액션 리소스 해제
* **폴링(Polling) 메서드**:
  * `WasPressedThisFrame()`: 이번 프레임에 액션이 시작되었는지 확인
  * `IsPressed()`: 액션이 눌려 있는 상태인지 확인
  * `WasReleasedThisFrame()`: 이번 프레임에 액션이 해제되었는지 확인
  * `ReadValue<T>()`: 액션의 현재 입력 값 읽기
* **콜백 이벤트 (`Action<InputAction.CallbackContext>`)**:
  * `started`: 입력이 처음 감지되었을 때
  * `performed`: 입력 조건(Press, Hold, Tap 등)이 충족되어 실행될 때
  * `canceled`: 입력이 중단되거나 손을 뗐을 때

### `InputAction.CallbackContext` 주요 멤버
* `context.ReadValue<T>()`: 콜백 시점의 입력 값 읽기
* `context.started` / `context.performed` / `context.canceled`: 현재 콜백 단계 확인
* `context.phase`: `InputActionPhase` (`Disabled`, `Waiting`, `Started`, `Performed`, `Canceled`)
* `context.control`: 실제 입력을 발생시킨 `InputControl` 참조
* `context.action`: 이벤트를 발생시킨 `InputAction` 참조
* `context.duration`: 입력이 유지된 시간(초)

---

## 6. `PlayerInput` 컴포넌트 및 UI 연동 키워드

* **`PlayerInput`**: 게임오브젝트에 부착하여 `.inputactions` 에셋과 이벤트를 자동 연결하는 컴포넌트
  * `Notification Behavior`:
    * `Send Messages` / `Broadcast Messages`: `On[ActionName](InputValue value)` 형태 메서드 자동 호출
    * `Invoke Unity Events`: 인스펙터에서 이벤트 드래그 연결
    * `Invoke C Sharp Events`: 코드에서 `playerInput.onActionTriggered` 구독
* **`InputSystemUIInputModule`**: 새 Input System 환경에서 `Canvas` / `EventSystem` UI 클릭·터치를 처리하는 모듈 (기존 `StandaloneInputModule` 대체)

---

## 7. `InputSystem` 전역 정적 유틸리티

| 키워드 / 멤버 | 설명 |
| :--- | :--- |
| **`InputSystem.onDeviceChange`** | 장치 연결, 해제, 활성화 상태 변경 시 호출되는 이벤트 |
| **`InputSystem.onAnyButtonPress`** | 어떤 장치든 아무 버튼이나 눌렸을 때 감지하는 옵저버블 스트림 |
| **`InputSystem.settings`** | 프로젝트의 `InputSettings` 에셋 접근 |
| **`InputSystem.Update()`** | 수동 입력 업데이트 트리거 (특수 프레임 제어 시) |
| **`InputSystem.EnableDevice()` / `DisableDevice()`** | 특정 입력 장치 활성화/비활성화 제어 |

---

## 8. 실전 코드 스니펫 요약

### A. 장치 직접 폴링 방식 (빠른 프로토타입용)
```csharp
using UnityEngine;
using UnityEngine.InputSystem;

public class QuickInputExample : MonoBehaviour
{
    private void Update()
    {
        // 키보드 A키
        if (Keyboard.current != null && Keyboard.current.aKey.wasPressedThisFrame)
        {
            Debug.Log("A키 눌림");
        }

        // 마우스 좌클릭
        if (Mouse.current != null && Mouse.current.leftButton.wasPressedThisFrame)
        {
            Vector2 mousePos = Mouse.current.position.ReadValue();
            Debug.Log($"마우스 클릭 위치: {mousePos}");
        }

        // 모바일 터치
        if (Touchscreen.current != null && Touchscreen.current.primaryTouch.press.wasPressedThisFrame)
        {
            Vector2 touchPos = Touchscreen.current.primaryTouch.position.ReadValue();
            Debug.Log($"터치 위치: {touchPos}");
        }
    }
}
```

### B. `InputAction` 바인딩 방식 (확장·유지보수용)
```csharp
using UnityEngine;
using UnityEngine.InputSystem;

public class ActionInputExample : MonoBehaviour
{
    [SerializeField] private InputAction swapAction;

    private void OnEnable()
    {
        swapAction.Enable();
        swapAction.performed += OnSwapPerformed;
    }

    private void OnDisable()
    {
        swapAction.performed -= OnSwapPerformed;
        swapAction.Disable();
    }

    private void OnSwapPerformed(InputAction.CallbackContext context)
    {
        Debug.Log($"파츠 교체 액션 실행! 입력 장치: {context.control.device.displayName}");
    }
}
```