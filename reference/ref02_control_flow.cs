// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        ref02_control_flow.cs
// Topic:       C# control flow (C&P Primers)
// Description: Self-study reference: if/else, && || !, ?:,
//              switch, loops, break/continue, validation.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Reference 2
// Making decisions and repeating things
//
// This file isn't taught during the session. It covers the control flow
// the Blackjack build uses. Run it and read the comments alongside the
// output.
//
//   dotnet run ref02_control_flow.cs
//
// Sections:
//   1. if / else if / else, and comparisons
//   2. Combining conditions: &&, ||, !
//   3. The ?: conditional operator
//   4. switch statements and switch expressions
//   5. for, foreach, while and do-while loops
//   6. break and continue
//   7. The "keep asking until it's valid" pattern
//
// In C#, curly braces { } mark which lines belong to an if or a loop.
// Indentation is for people; the compiler only looks at the braces.

using System;

// ----------------------------------------------------------------------------
// 1. if / else if / else, and comparisons
// ----------------------------------------------------------------------------
Console.WriteLine("1. Decisions");

// Comparisons give a bool:
//   ==  equal        !=  not equal
//   <   less than    <=  less than or equal
//   >   greater      >=  greater or equal
// = assigns; == compares. if (x = 5) won't compile in C#, which saves you
// from a classic bug.
int total = 19;

// C# checks each condition from the top and runs the FIRST block whose
// condition is true. else runs only if none matched.
if (total > 21)
{
    Console.WriteLine("   Bust.");
}
else if (total == 21)
{
    Console.WriteLine("   Twenty-one!");
}
else if (total >= 17)
{
    Console.WriteLine("   A strong hand.");   // this one runs
}
else
{
    Console.WriteLine("   You might want to hit.");
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 2. Combining conditions: &&, ||, !
// ----------------------------------------------------------------------------
Console.WriteLine("2. && || !");

int cardCount = 2;
bool isBlackjack = cardCount == 2 && total == 21;   // && : both must be true
bool gameOver = total > 21 || total == 21;          // || : at least one true
bool stillPlaying = !gameOver;                      // !  : flips true/false
Console.WriteLine($"   isBlackjack {isBlackjack}, gameOver {gameOver}, stillPlaying {stillPlaying}");

// && and || stop as soon as they know the answer ("short-circuit"). Here,
// if the text is empty, text[0] would crash, but it's never reached.
string text = "";
bool startsWithH = text.Length > 0 && text[0] == 'h';
Console.WriteLine($"   safe check on empty text: {startsWithH}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 3. The ?: conditional operator
// ----------------------------------------------------------------------------
Console.WriteLine("3. ?:");

// condition ? valueIfTrue : valueIfFalse  picks one of two values.
int cards = 1;
Console.WriteLine($"   You have {cards} card{(cards == 1 ? "" : "s")}.");
cards = 3;
Console.WriteLine($"   You have {cards} card{(cards == 1 ? "" : "s")}.");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 4. switch statements and switch expressions
// ----------------------------------------------------------------------------
Console.WriteLine("4. switch");

// A switch STATEMENT runs different code for different values. Each case
// must end with break (or return).
string rank = "Q";
switch (rank)
{
    case "A":
        Console.WriteLine("   An Ace: 1 or 11.");
        break;
    case "J":
    case "Q":
    case "K":
        Console.WriteLine("   A picture card: 10.");   // "Q" lands here
        break;
    default:
        Console.WriteLine("   A number card.");
        break;
}

// A switch EXPRESSION gives back a value. It's shorter when every case
// just produces a value. _ matches anything (like default).
int value = rank switch
{
    "A" => 11,
    "J" or "Q" or "K" => 10,
    _ => int.Parse(rank)
};
Console.WriteLine($"   {rank} counts as {value}");

// Cases can also test ranges with relational patterns.
string advice = total switch
{
    > 21 => "bust",
    21 => "perfect",
    >= 17 => "stand",
    _ => "hit"
};
Console.WriteLine($"   With {total}, the advice is: {advice}");
Console.WriteLine();

// ----------------------------------------------------------------------------
// 5. for, foreach, while and do-while loops
// ----------------------------------------------------------------------------
Console.WriteLine("5. Loops");

// for: when you're counting. for (start; keep going while; after each loop)
for (int i = 1; i <= 3; i++)
{
    Console.WriteLine($"   for: deal card {i}");
}

// Counting DOWN, as the Fisher-Yates shuffle does.
for (int i = 3; i > 0; i--)
{
    Console.WriteLine($"   for: {i}...");
}

// foreach: once for every item in an array or list. Use it when you don't
// need the position.
string[] suits = { "Spades", "Hearts", "Diamonds", "Clubs" };
foreach (string suit in suits)
{
    Console.WriteLine($"   foreach: {suit}");
}

// while: repeats AS LONG AS the condition is true. It checks BEFORE each
// time round, so it might run zero times. The dealer's turn is a while loop.
int dealerTotal = 12;
while (dealerTotal < 17)
{
    dealerTotal += 3;
    Console.WriteLine($"   while: dealer draws, now {dealerTotal}");
}

// do-while: checks AFTER each time round, so it always runs at least once.
// "Play a hand, then ask if they want another" fits this exactly.
int handsPlayed = 0;
do
{
    handsPlayed++;
    Console.WriteLine($"   do-while: playing hand {handsPlayed}");
} while (handsPlayed < 2);
Console.WriteLine();

// ----------------------------------------------------------------------------
// 6. break and continue
// ----------------------------------------------------------------------------
Console.WriteLine("6. break / continue");

// continue: skip the rest of THIS time round and go to the next.
// break:    leave the loop completely.
string[] hand = { "7", "joker", "K", "A", "5" };
int runningTotal = 0;
foreach (string card in hand)
{
    if (card == "joker")
    {
        Console.WriteLine("   skipping the joker");
        continue;
    }
    int cardValue = card switch { "A" => 11, "J" or "Q" or "K" => 10, _ => int.Parse(card) };
    runningTotal += cardValue;
    Console.WriteLine($"   added {card}, total {runningTotal}");
    if (runningTotal > 21)
    {
        Console.WriteLine("   over 21, stop counting");
        break;
    }
}
Console.WriteLine();

// ----------------------------------------------------------------------------
// 7. The "keep asking until it's valid" pattern
// ----------------------------------------------------------------------------
Console.WriteLine("7. Input validation");

// while (true) loops forever ON PURPOSE. The only way out is break (or
// return, inside a method). Bad answers print a message and go round again.
string choice;
while (true)
{
    Console.Write("   Hit or stand? (h/s): ");
    string? input = Console.ReadLine();
    if (input == null)
    {
        choice = "s";   // input ended: treat it as stand
        Console.WriteLine();
        break;
    }
    choice = input.Trim().ToLower();
    if (choice == "h" || choice == "s")
    {
        break;
    }
    Console.WriteLine("     Please type h or s.");
}
Console.WriteLine($"   You chose {(choice == "h" ? "hit" : "stand")}.");
