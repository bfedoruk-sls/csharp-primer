// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        ref01_basics_and_io.cs
// Topic:       C# basics (C&P Primers)
// Description: Self-study reference: types, var, conversions,
//              interpolation, string methods and input.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Reference 1
// Variables, types, output and input
//
// This file isn't taught during the session. It covers the C# basics the
// Blackjack build uses, so you can read it at your own pace. Run it and
// read the comments alongside the output.
//
//   dotnet run ref01_basics_and_io.cs
//
// Sections:
//   1. Variables and the main types
//   2. var, and converting between types
//   3. Writing output, and string interpolation
//   4. String methods we use in Blackjack
//   5. Reading input, null, and TryParse

using System;

// ----------------------------------------------------------------------------
// 1. Variables and the main types
// ----------------------------------------------------------------------------
// C# is statically typed: every variable has a type, fixed when it's
// declared, and the compiler stops you putting the wrong kind of value in.
Console.WriteLine("1. Types");

int chips = 100;              // whole numbers
double winRate = 0.42;        // numbers with a decimal point
decimal price = 19.99m;       // exact decimals, for money (note the m)
bool playing = true;          // true or false
char suitLetter = 'H';        // ONE character, in single quotes
string name = "Blackjack";    // text, in double quotes

Console.WriteLine($"   int {chips}, double {winRate}, decimal {price}");
Console.WriteLine($"   bool {playing}, char {suitLetter}, string {name}");

// const: a value fixed at compile time that can never change.
const int MaxBet = 500;
Console.WriteLine($"   const MaxBet = {MaxBet}");

// chips = "lots";  <- this line would not compile: a string isn't an int.
Console.WriteLine();

// ----------------------------------------------------------------------------
// 2. var, and converting between types
// ----------------------------------------------------------------------------
Console.WriteLine("2. var and conversions");

// var lets the compiler work out the type from the value. The variable is
// still strongly typed: total below IS an int, forever. (GetType().Name
// says Int32 and String: int and string are C#'s short names for the
// .NET types System.Int32 and System.String.)
var total = 17;
var label = "soft";
Console.WriteLine($"   {total} is an {total.GetType().Name}, {label} is a {label.GetType().Name}");

// Converting:
//   int.Parse("7")        text -> int (crashes if the text isn't a number)
//   7.ToString()          anything -> text
//   (int)19.99            double -> int, cutting off the decimals (19)
//   (double)7             int -> double
int parsed = int.Parse("7");
string asText = 21.ToString();
int cutOff = (int)19.99;
Console.WriteLine($"   int.Parse(\"7\") + 1 = {parsed + 1}");
Console.WriteLine($"   21.ToString() + \"!\" = {asText + "!"}");
Console.WriteLine($"   (int)19.99 = {cutOff}");

// Integer division throws away the remainder. Make one side a double to
// keep the decimals.
Console.WriteLine($"   7 / 2 = {7 / 2},  7 / 2.0 = {7 / 2.0},  7 % 2 = {7 % 2} (remainder)");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 3. Writing output, and string interpolation
// ----------------------------------------------------------------------------
Console.WriteLine("3. Output");

// WriteLine ends with a new line; Write doesn't.
Console.Write("   one ");
Console.Write("line");
Console.WriteLine();

// $"..." puts values in { } straight into the text. You can put any
// expression in the braces, and add formatting after a colon or comma:
//   {x,-10}   pad to 10 characters, left-aligned (,10 is right-aligned)
//   {x:F2}    2 decimal places        {x:C}   as currency
//   {x:P0}    as a percentage
Console.WriteLine($"   {"Player",-10}|{chips,6} chips");
Console.WriteLine($"   {"Dealer",-10}|{250,6} chips");
Console.WriteLine($"   win rate {winRate:P0}, price {price:F2}");

// Escapes inside strings: \n new line, \t tab, \" a quote, \\ a backslash.
Console.WriteLine("   He said \"hit me\".\n   (That was a new line.)");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 4. String methods we use in Blackjack
// ----------------------------------------------------------------------------
Console.WriteLine("4. String methods");

string typed = "  Hit \n";
// Strings never change. Each method gives back a NEW string.
Console.WriteLine($"   Trim():            [{typed.Trim()}]");
Console.WriteLine($"   Trim().ToLower():  [{typed.Trim().ToLower()}]");
Console.WriteLine($"   ToUpper():         [{"stand".ToUpper()}]");
Console.WriteLine($"   Length of \"Hearts\": {"Hearts".Length}");
Console.WriteLine($"   \"Hearts\"[0]:        {"Hearts"[0]}");
Console.WriteLine($"   Contains(\"ear\"):    {"Hearts".Contains("ear")}");
Console.WriteLine($"   string.Join:       {string.Join(", ", new[] { "A", "K", "7" })}");

// == compares the TEXT of two strings in C# (unlike some languages).
string a = "hit";
string b = "HIT".ToLower();
Console.WriteLine($"   \"hit\" == \"HIT\".ToLower(): {a == b}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 5. Reading input, null, and TryParse
// ----------------------------------------------------------------------------
Console.WriteLine("5. Input");

// Console.ReadLine() returns what the player typed, as a string. If the
// input has ENDED (Ctrl+Z then Enter on Windows, Ctrl+D on macOS/Linux,
// or the end of a file piped in), it returns null instead.
//
// string? means "a string, or null". The compiler warns you if you use a
// string? without first checking it isn't null.
Console.Write("   What's your name? ");
string? nameInput = Console.ReadLine();

// ?? means "use the left side, unless it's null, then use the right".
string playerName = (nameInput ?? "").Trim();
if (playerName == "")
{
    playerName = "friend";
}

Console.Write("   How many chips will you bet? ");
string betText = (Console.ReadLine() ?? "").Trim();

// int.Parse crashes on text like "ten". int.TryParse doesn't: it returns
// true or false, and gives the number back through an "out" parameter.
if (int.TryParse(betText, out int bet))
{
    Console.WriteLine($"   Hi {playerName}! Doubled, your bet would be {bet * 2}.");
}
else
{
    Console.WriteLine($"   Hi {playerName}! \"{betText}\" isn't a whole number, so no bet.");
}
