// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        ref04_collections.cs
// Topic:       C# collections (C&P Primers)
// Description: Self-study reference: arrays, List<T>,
//              Dictionary, HashSet and a little LINQ.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Reference 4
// Arrays, lists, dictionaries and a little LINQ
//
// This file isn't taught during the session. It covers the collections
// the Blackjack build uses, plus a couple you'll often want next.
//
//   array       fixed length, set when it's made          string[]
//   List<T>     grows and shrinks                         List<Card>
//   Dictionary  look up a value by a key                  Dictionary<string, int>
//   HashSet<T>  no duplicates, fast "does it contain"     HashSet<string>
//
//   dotnet run ref04_collections.cs

using System;
using System.Collections.Generic;
using System.Linq;

// ----------------------------------------------------------------------------
// 1. Arrays
// ----------------------------------------------------------------------------
Console.WriteLine("1. Arrays");

// An array's length is fixed when it's created.
string[] suits = { "Spades", "Hearts", "Diamonds", "Clubs" };
int[] scores = new int[3];   // three ints, all starting at 0

Console.WriteLine($"   suits.Length = {suits.Length}, first = {suits[0]}, last = {suits[suits.Length - 1]}");
// C# 8 added "index from end": ^1 is the last item.
Console.WriteLine($"   suits[^1] = {suits[^1]}");

scores[1] = 21;
Console.WriteLine($"   scores: {string.Join(", ", scores)}");

// Reading past the end throws IndexOutOfRangeException. Unlike C++, C#
// always checks, so you get a clear error instead of garbage.
try
{
    Console.WriteLine(suits[4]);
}
catch (IndexOutOfRangeException)
{
    Console.WriteLine("   suits[4] doesn't exist: IndexOutOfRangeException");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 2. List<T>
// ----------------------------------------------------------------------------
Console.WriteLine("2. List<T>");

// <string> says what the list holds. It can only hold that type.
List<string> hand = new List<string>();
hand.Add("K");
hand.Add("7");
hand.Add("A");
Console.WriteLine($"   hand: {string.Join(", ", hand)}  (Count = {hand.Count})");

hand.Insert(0, "2");                 // put at a position
hand.Remove("7");                    // remove the first "7"
hand.RemoveAt(hand.Count - 1);       // remove the last item
Console.WriteLine($"   after Insert, Remove, RemoveAt: {string.Join(", ", hand)}");
Console.WriteLine($"   Contains(\"K\"): {hand.Contains("K")}, IndexOf(\"K\"): {hand.IndexOf("K")}");

// A list can start with values, using a collection initializer.
List<int> values = new List<int> { 10, 7, 11 };

// Loop with foreach when you just need each item...
foreach (int v in values)
{
    Console.WriteLine($"   value {v}");
}
// ...or with for when you need the position (or want to change items).
for (int i = 0; i < values.Count; i++)
{
    values[i] = values[i] * 2;
}
Console.WriteLine($"   doubled: {string.Join(", ", values)}");

// Don't Add or Remove inside a foreach over the same list: C# throws
// InvalidOperationException ("Collection was modified").
Console.WriteLine();

// ----------------------------------------------------------------------------
// 3. Dictionary<TKey, TValue>
// ----------------------------------------------------------------------------
Console.WriteLine("3. Dictionary");

Dictionary<string, int> cardValues = new Dictionary<string, int>
{
    ["J"] = 10,
    ["Q"] = 10,
    ["K"] = 10,
    ["A"] = 11
};
cardValues["10"] = 10;               // add (or replace) a key
Console.WriteLine($"   cardValues[\"Q\"] = {cardValues["Q"]}");

// Looking up a missing key throws KeyNotFoundException.
// TryGetValue checks and fetches in one go.
if (cardValues.TryGetValue("7", out int seven))
{
    Console.WriteLine($"   7 is worth {seven}");
}
else
{
    Console.WriteLine("   no entry for 7");
}

// Counting with a dictionary: how many of each suit in a hand?
string[] handSuits = { "Hearts", "Spades", "Hearts", "Clubs", "Hearts" };
Dictionary<string, int> suitCounts = new Dictionary<string, int>();
foreach (string suit in handSuits)
{
    suitCounts[suit] = suitCounts.GetValueOrDefault(suit, 0) + 1;
}
foreach (KeyValuePair<string, int> pair in suitCounts)
{
    Console.WriteLine($"   {pair.Key}: {pair.Value}");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 4. HashSet<T>
// ----------------------------------------------------------------------------
Console.WriteLine("4. HashSet");

// A HashSet holds each value at most once. Add returns false if the value
// was already there, which makes it handy for spotting repeats.
HashSet<string> dealt = new HashSet<string>();
foreach (string card in new[] { "K-Hearts", "7-Spades", "K-Hearts" })
{
    bool added = dealt.Add(card);
    Console.WriteLine($"   Add({card}): {(added ? "new" : "already dealt!")}");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 5. A little LINQ
// ----------------------------------------------------------------------------
Console.WriteLine("5. LINQ");

// LINQ (using System.Linq) adds methods for asking questions of a
// collection in one line. The => parts are small functions called lambdas:
// "c => c > 9" means "given c, is c greater than 9?".
List<int> cards = new List<int> { 10, 4, 11, 10, 2 };
Console.WriteLine($"   Sum: {cards.Sum()}  Max: {cards.Max()}  Average: {cards.Average():F1}");
Console.WriteLine($"   Count(c => c >= 10): {cards.Count(c => c >= 10)}");
Console.WriteLine($"   Any(c => c == 11): {cards.Any(c => c == 11)}");
Console.WriteLine($"   Where(c => c < 10): {string.Join(", ", cards.Where(c => c < 10))}");
Console.WriteLine($"   OrderBy(c => c): {string.Join(", ", cards.OrderBy(c => c))}");
Console.WriteLine($"   Select(c => c * 2): {string.Join(", ", cards.Select(c => c * 2))}");
