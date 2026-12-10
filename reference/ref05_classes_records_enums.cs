// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        ref05_classes_records_enums.cs
// Topic:       C# classes and types (C&P Primers)
// Description: Self-study reference: classes, properties,
//              static, records, enums, equality and null.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Reference 5
// Classes, records, enums and null
//
// This file isn't taught during the session. It covers the ways to make
// your own types that the Blackjack build uses from step 2 onwards.
//
//   dotnet run ref05_classes_records_enums.cs
//
// Sections:
//   1. Classes: fields, constructors, methods
//   2. Properties, and private set
//   3. static: belonging to the type, not to each object
//   4. Records: types that are mostly data
//   5. Enums: a fixed set of named values
//   6. Reference equality vs value equality
//   7. null, ?, ?? and ?.
//
// Type definitions (class, record, enum) go AFTER the top-level
// statements, so the definitions are at the bottom of this file.

using System;
using System.Collections.Generic;

// ----------------------------------------------------------------------------
// 1. Classes: fields, constructors, methods
// ----------------------------------------------------------------------------
Console.WriteLine("1. Classes");

// new runs the constructor and gives back a new object.
Wallet mine = new Wallet("Ben", 100);
Wallet yours = new Wallet("Sam", 50);

mine.Bet(30);
yours.Win(20);
Console.WriteLine($"   {mine}");
Console.WriteLine($"   {yours}");

// mine.chips = 1000000;  <- won't compile: chips is private.
Console.WriteLine();

// ----------------------------------------------------------------------------
// 2. Properties, and private set
// ----------------------------------------------------------------------------
Console.WriteLine("2. Properties");

// Chips is a property with a public get and a private set: everyone can
// read it, only Wallet's own methods can change it.
Console.WriteLine($"   mine.Chips = {mine.Chips}, mine.IsBroke = {mine.IsBroke}");
mine.Bet(70);
Console.WriteLine($"   after betting 70: Chips = {mine.Chips}, IsBroke = {mine.IsBroke}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 3. static: belonging to the type, not to each object
// ----------------------------------------------------------------------------
Console.WriteLine("3. static");

// Wallet.Created is shared by every Wallet; you reach it through the class
// name, not through an object.
Console.WriteLine($"   Wallets created so far: {Wallet.Created}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 4. Records: types that are mostly data
// ----------------------------------------------------------------------------
Console.WriteLine("4. Records");

// One line declares the type, its properties and its constructor.
Card kingOfHearts = new Card("K", "Hearts");
Console.WriteLine($"   {kingOfHearts}");                      // a useful ToString for free
Console.WriteLine($"   Rank: {kingOfHearts.Rank}, Suit: {kingOfHearts.Suit}");

// Records can't be changed after they're made (they're "immutable"), but
// "with" makes a copy with some values changed.
Card kingOfSpades = kingOfHearts with { Suit = "Spades" };
Console.WriteLine($"   with: {kingOfSpades}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 5. Enums: a fixed set of named values
// ----------------------------------------------------------------------------
Console.WriteLine("5. Enums");

Outcome result = Outcome.Push;
Console.WriteLine($"   result = {result}");

// Behind the scenes each enum value is a number (0, 1, 2, ...).
Console.WriteLine($"   (int)Outcome.Push = {(int)Outcome.Push}");

// Loop over every value of an enum.
foreach (Outcome o in Enum.GetValues<Outcome>())
{
    string meaning = o switch
    {
        Outcome.Win => "you get double your bet back",
        Outcome.Push => "you get your bet back",
        Outcome.Lose => "the dealer keeps your bet",
        _ => "?"
    };
    Console.WriteLine($"   {o}: {meaning}");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 6. Reference equality vs value equality
// ----------------------------------------------------------------------------
Console.WriteLine("6. Equality");

// Two CLASS objects are == only if they are the very same object.
Wallet a = new Wallet("Ana", 10);
Wallet b = new Wallet("Ana", 10);
Console.WriteLine($"   two Wallets with the same data: a == b is {a == b}");

// Two RECORDS are == if all their values match.
Card c1 = new Card("A", "Spades");
Card c2 = new Card("A", "Spades");
Console.WriteLine($"   two Cards with the same data: c1 == c2 is {c1 == c2}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 7. null, ?, ?? and ?.
// ----------------------------------------------------------------------------
Console.WriteLine("7. null");

// null means "no object". With nullable checking on (the default in new
// projects), a type with ? may be null and a type without ? may not.
Card? noCard = null;
Card? someCard = new Card("7", "Clubs");

// ?. : "if it's null, stop and give null; otherwise carry on"
// ?? : "use the left side unless it's null"
Console.WriteLine($"   noCard?.Rank ?? \"none\" = {noCard?.Rank ?? "none"}");
Console.WriteLine($"   someCard?.Rank ?? \"none\" = {someCard?.Rank ?? "none"}");

// Calling a method on null throws NullReferenceException, one of the most
// common errors in C#. Checking first avoids it.
if (noCard != null)
{
    Console.WriteLine(noCard.Rank);
}
else
{
    Console.WriteLine("   noCard is null, so we don't touch it");
}


// ============================================================================
// Type definitions
// ============================================================================

// A class bundles data (fields) with the code that works on it (methods).
class Wallet
{
    // static: one counter shared by every Wallet.
    public static int Created { get; private set; }

    // A field: private, so only Wallet's own methods can touch it.
    private readonly string owner;

    // An auto-property: public get, private set.
    public int Chips { get; private set; }

    // A computed property: worked out every time it's read.
    public bool IsBroke => Chips == 0;

    // The constructor: runs when someone writes new Wallet(...).
    public Wallet(string owner, int startingChips)
    {
        this.owner = owner;
        Chips = startingChips;
        Created++;
    }

    public void Bet(int amount)
    {
        // Guard against nonsense. Throwing an exception stops the program
        // (unless caught), which is better than quietly going wrong.
        if (amount < 0 || amount > Chips)
        {
            throw new ArgumentOutOfRangeException(nameof(amount), "Can't bet that much.");
        }
        Chips -= amount;
    }

    public void Win(int amount)
    {
        Chips += amount;
    }

    // Every type has a ToString(); overriding it controls how it prints.
    public override string ToString() => $"{owner} has {Chips} chips";
}

// A record: the compiler writes the constructor, properties, ToString and
// value-based == for you.
record Card(string Rank, string Suit);

// An enum: an Outcome is always exactly one of these.
enum Outcome
{
    Win,
    Push,
    Lose
}
