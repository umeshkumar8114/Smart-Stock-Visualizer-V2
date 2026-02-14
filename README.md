Project Title: Smart Stock Trader & Pattern Recognizer
Overview
An advanced C# Windows Forms application that simulates real-time market data and utilizes a custom-built pattern recognition engine to identify technical analysis signals.

Key Technical Features

SmartCandlestick Engine: Inherits from the base Candlestick class to calculate "anatomy" properties (Body Range, Upper/Lower Tail, and Bullish/Bearish bias) in real-time.

Abstract Recognizer Framework: Implements an Abstract Base Class (Recognizer) to standardize pattern detection. This allows for scalable "plug-and-play" recognition of:

Single-Bar Patterns: Dojis (Dragonfly/Gravestone), Marubozus, Hammers, and Inverted Hammers.

Multi-Bar Patterns: Engulfing and Harami patterns.

Real-Time Simulation: Integrated a high-precision Timer (100ms - 2000ms) with 2-way Data Binding between a ScrollBar and TextBox for interval control.

Dynamic UI Annotations: Uses RectangleAnnotation and ArrowAnnotation to visually flag detected patterns on the live chart based on User selection via a ComboBox.

Design Patterns Used

Inheritance & Polymorphism: Leveraging an abstract Recognizer class to manage multiple concrete pattern subclasses.

Data Binding: Synchronizing UI elements for a seamless user experience.
