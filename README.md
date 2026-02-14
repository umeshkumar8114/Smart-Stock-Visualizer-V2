# Smart Stock Visualizer (V2)
### Technical Analysis & Pattern Recognition Engine

An advanced C# Windows Forms application that simulates real-time market data and utilizes a custom-built pattern recognition engine to identify technical analysis signals.

---

## 🚀 Key Features

### 1. Real-Time Ticker Simulation
* **Dynamic Timer:** Integrated a high-precision `Timer` (100ms - 2000ms) to simulate live market movements.
* **Dual-Control UI:** Features a scrollbar for speed control with **2-way Data Binding** to a textbox for manual entry.

### 2. Smart Analysis Engine
* **SmartCandlestick Class:** Inherits from the base `Candlestick` class to automatically calculate:
    * **Anatomy:** Body Range, Upper/Lower Tail ranges.
    * **Sentiment:** Boolean logic for `isBullish` and `isBearish`.
* **Pattern Recognizers:** Uses an **Abstract Base Class** (`Recognizer`) and inheritance to detect:
    * **1-Candle:** Dojis (Regular, Dragonfly, Gravestone), Marubozus, Hammers, and Inverted Hammers.
    * **2-Candle:** Engulfing and Harami patterns.

### 3. Visual Annotations
* **Dynamic UI:** Users select patterns via a `ComboBox`.
* **Charting:** Matching patterns are instantly highlighted on the chart using `RectangleAnnotation` or `ArrowAnnotation`.

---

## 🛠️ Technical Stack
* **Language:** C#
* **Framework:** .NET Framework / Windows Forms
* **IDE:** Visual Studio 2022
* **Architecture:** Object-Oriented Programming (Polymorphism, Abstraction, Inheritance)

---

## 📂 Project Structure
* `/Models`: Contains `Candlestick.cs` and the derived `SmartCandlestick.cs`.
* `/Recognizers`: Contains the abstract `Recognizer.cs` and all concrete pattern logic (e.g., `Recognizer_Doji.cs`).
* `/Forms`: UI logic for the multi-form stock display and real-time controls.

---

## 📸 How to Use
1. Load a stock data file (CSV format).
2. Use the **Scrollbar** to start the real-time simulation.
3. Select a pattern from the **Dropdown Menu** to highlight technical signals on the chart.
