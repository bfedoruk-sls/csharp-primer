// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        ref03_methods.cs
// Topic:       C# methods (C&P Primers)
// Description: Self-study reference: parameters, return,
//              tuples, out, optional and params, ref,
//              overloading.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Reference 3
// Methods
//
// This file isn't taught during the session. It covers how methods
// (functions) work in C#, which the Blackjack build relies on from step 2.
//
//   dotnet run ref03_methods.cs
//
// Sections:
//   1. Defining and calling a method
//   2. Parameters and return values
//   3. Returning more than one value: tuples and out
//   4. Optional parameters and named arguments
//   5. params: any number of arguments
//   6. Value types vs reference types when you pass them in
//   7. Expression-bodied methods with =>
//   8. Overloading: same name, different parameters
//
// In a file with top-level statements (like this one), methods written
// among the statements are "local functions". In a class they're just
// "methods". They work the same way.

using System;
using System.Collections.Generic;

// ----------------------------------------------------------------------------
// 1. Defining and calling a method
// ----------------------------------------------------------------------------
Console.WriteLine("1. Calling a method");
SayWelcome();
SayWelcome();   // call it as often as you like
Console.WriteLine();

// void means the method doesn't give back a value.
// A local function can be called above where it's written.
void SayWelcome()
{
    Console.WriteLine("   Welcome to the table!");
}

// ----------------------------------------------------------------------------
// 2. Parameters and return values
// ----------------------------------------------------------------------------
Console.WriteLine("2. Parameters and return");

// Each parameter has a type. The return type comes before the name.
int CardValue(string rank)
{
    if (rank == "A") return 11;
    if (rank == "J" || rank == "Q" || rank == "K") return 10;
    return int.Parse(rank);
}

Console.WriteLine($"   CardValue(\"K\") = {CardValue("K")}");
Console.WriteLine($"   CardValue(\"7\") = {CardValue("7")}");

// return ends the method at once. The compiler checks that every path
// through a non-void method ends with a return.
bool IsPictureCard(string rank)
{
    return rank == "J" || rank == "Q" || rank == "K";
}
Console.WriteLine($"   IsPictureCard(\"Q\") = {IsPictureCard("Q")}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 3. Returning more than one value: tuples and out
// ----------------------------------------------------------------------------
Console.WriteLine("3. Tuples and out");

// A tuple bundles several values. Name the parts to make it readable.
(int Total, bool IsSoft) Score(string first, string second)
{
    int total = CardValue(first) + CardValue(second);
    bool hasAce = first == "A" || second == "A";
    if (total > 21) total -= 10;   // two Aces: one becomes 1
    return (total, hasAce && total <= 21);
}

// Take the tuple apart into two variables ("deconstruction")...
(int total, bool soft) = Score("A", "6");
Console.WriteLine($"   A + 6 = {total}, soft: {soft}");
// ...or keep it whole and use the names.
var result = Score("K", "8");
Console.WriteLine($"   K + 8 = {result.Total}, soft: {result.IsSoft}");

// out parameters are the older way to return extra values. You meet them
// in the library, like int.TryParse(text, out int number).
bool TrySplitCard(string card, out string rank, out string suit)
{
    string[] parts = card.Split(' ');
    if (parts.Length != 2)
    {
        rank = "";
        suit = "";
        return false;
    }
    rank = parts[0];
    suit = parts[1];
    return true;
}
if (TrySplitCard("Q Hearts", out string r, out string s))
{
    Console.WriteLine($"   split: rank {r}, suit {s}");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 4. Optional parameters and named arguments
// ----------------------------------------------------------------------------
Console.WriteLine("4. Optional parameters");

// A parameter with = value is optional. Callers can name arguments, which
// makes calls with true/false easier to read.
void ShowHand(string owner, string cards, bool hideSecond = false)
{
    Console.WriteLine($"   {owner}: {(hideSecond ? cards.Split(' ')[0] + " [??]" : cards)}");
}
ShowHand("You", "K 7");
ShowHand("Dealer", "9 Q", hideSecond: true);
Console.WriteLine();

// ----------------------------------------------------------------------------
// 5. params: any number of arguments
// ----------------------------------------------------------------------------
Console.WriteLine("5. params");

// params collects however many arguments are passed into one array.
int AddUp(params int[] numbers)
{
    int sum = 0;
    foreach (int n in numbers) sum += n;
    return sum;
}
Console.WriteLine($"   AddUp(10, 7) = {AddUp(10, 7)}");
Console.WriteLine($"   AddUp(2, 3, 4, 10) = {AddUp(2, 3, 4, 10)}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 6. Value types vs reference types when you pass them in
// ----------------------------------------------------------------------------
Console.WriteLine("6. Value vs reference");

// int, double, bool, char and structs are VALUE types: a method gets its
// own copy, so changing the parameter doesn't change the caller's variable.
//
// Lists, arrays and class objects are REFERENCE types: a method gets a
// reference to the SAME object, so changes to the object are seen by the
// caller. That's how Shuffle(deck) in step 2 shuffles the real deck.
void AddBonus(int amount)
{
    amount += 50;   // changes the copy only
}
void AddCard(List<string> hand)
{
    hand.Add("A");   // changes the caller's list
}

int chips = 100;
AddBonus(chips);
Console.WriteLine($"   chips after AddBonus: {chips} (unchanged)");

List<string> myHand = new List<string> { "K" };
AddCard(myHand);
Console.WriteLine($"   hand after AddCard: {string.Join(", ", myHand)}");

// ref lets a method change the caller's value-type variable.
void AddBonusForReal(ref int amount)
{
    amount += 50;
}
AddBonusForReal(ref chips);
Console.WriteLine($"   chips after AddBonusForReal: {chips}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 7. Expression-bodied methods with =>
// ----------------------------------------------------------------------------
Console.WriteLine("7. =>");

// A method whose body is a single expression can be written with =>.
bool IsBust(int handTotal) => handTotal > 21;
Console.WriteLine($"   IsBust(25) = {IsBust(25)}, IsBust(20) = {IsBust(20)}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 8. Overloading: same name, different parameters
// ----------------------------------------------------------------------------
// Methods in a CLASS can share a name if their parameters differ; C#
// picks the one that matches the arguments. (Local functions can't be
// overloaded, so this example uses a small class.)
Console.WriteLine("8. Overloading");
Console.WriteLine($"   Describe(\"K\") = {Describer.Describe("K")}");
Console.WriteLine($"   Describe(\"K\", \"Hearts\") = {Describer.Describe("K", "Hearts")}");

static class Describer
{
    public static string Describe(string rank) => $"a {rank}";
    public static string Describe(string rank, string suit) => $"the {rank} of {suit}";
}
