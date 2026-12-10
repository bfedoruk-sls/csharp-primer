// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step01_draw_a_card.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 1 of 8. Draws two random cards: arrays,
//              Random, var and string interpolation.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 1 of 8: Drawing a random card
//
// Blackjack in one sentence: you and the dealer are each dealt cards, and
// whoever gets closer to 21 without going over wins.
//
// We start much smaller than that. In this step the program draws two
// random cards and shows them. Every later step will be this program plus
// one new idea.
//
// New ideas in this step:
//   - top-level statements: a C# program that is just a list of statements
//   - variables with a type, and var
//   - arrays, written with { } and read with [index]
//   - Random, and Next() to pick a random index
//   - string interpolation: $"..." with values in { }
//
// Run it (see README.md for other ways):
//   dotnet run step01_draw_a_card.cs

using System;

// A C# program usually starts inside a class with a Main method. Since
// C# 9 you can skip all that and just write statements at the top of the
// file, like this. The compiler wraps them in a Main method for you.

// An array holds a fixed number of values of the same type, in order.
// string[] means "an array of strings". The 13 ranks of a deck of cards:
string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };

// ...and the four suits.
string[] suits = { "Spades", "Hearts", "Diamonds", "Clubs" };

// Random makes random numbers. Giving it a number (a "seed") makes the
// sequence repeat exactly every time the program runs. That makes the
// first seven steps predictable, which is handy for demonstrations and
// testing. In step 8 we'll drop the seed to get a different game each time.
Random rng = new Random(2026);

// rng.Next(n) gives a random whole number from 0 up to n - 1. That's
// exactly the range of valid indexes for an array of length n, because
// arrays count from 0. ranks.Length is 13, so this picks index 0 to 12.
//
// var tells the compiler to work out the type itself. Here it can see
// that ranks[...] is a string, so firstRank is a string. It's still
// strongly typed: you can't later put a number into firstRank.
var firstRank = ranks[rng.Next(ranks.Length)];
var firstSuit = suits[rng.Next(suits.Length)];

var secondRank = ranks[rng.Next(ranks.Length)];
var secondSuit = suits[rng.Next(suits.Length)];

// $"..." is an interpolated string: anything in { } is replaced by its value.
Console.WriteLine("Welcome to Blackjack!");
Console.WriteLine($"Your first card:  {firstRank} of {firstSuit}");
Console.WriteLine($"Your second card: {secondRank} of {secondSuit}");

// Run this a few times with different seeds (change 2026 to any number).
// Sooner or later you'll draw the SAME card twice, like two Kings of
// Hearts, which can't happen with a real deck. Picking cards at random
// isn't the same as dealing from a deck. Next step: a real deck.
