// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step02_deck.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 2 of 8. A real 52-card deck: a Card
//              record, List<T>, nested loops and a Fisher-
//              Yates shuffle.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 2 of 8: A real deck of 52 cards
//
// In step 1, two random picks could give you the same card twice. A real
// deck can't do that: there's exactly one of each card, and once a card
// is dealt it's gone. So in this step we:
//   1. make our own Card type,
//   2. build all 52 cards into a list,
//   3. shuffle the list, and
//   4. deal by taking cards off the end.
//
// New ideas in this step:
//   - record: a quick way to make your own type that holds some values
//   - List<T>: a list that can grow and shrink, unlike an array
//   - nested foreach loops
//   - local functions: methods written among the top-level statements
//   - the Fisher-Yates shuffle
//
// Run it:
//   dotnet run step02_deck.cs

using System;
using System.Collections.Generic;

string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
string[] suits = { "Spades", "Hearts", "Diamonds", "Clubs" };
Random rng = new Random(2026);

// ---- NEW IN STEP 2 ---------------------------------------------------------
// List<Card> is a list that can only hold Cards. The <Card> part is called
// a type argument: List works with any type, and we say which one.
List<Card> deck = BuildDeck();
Shuffle(deck);

Console.WriteLine("Welcome to Blackjack!");
Console.WriteLine($"The deck has {deck.Count} cards.");

// Deal two cards to the player and two to the dealer, alternating, the
// way a real dealer does.
List<Card> playerHand = new List<Card>();
List<Card> dealerHand = new List<Card>();
playerHand.Add(Draw(deck));
dealerHand.Add(Draw(deck));
playerHand.Add(Draw(deck));
dealerHand.Add(Draw(deck));

// string.Join puts a separator between the items of a list and returns
// one string. It calls ToString() on each Card to get its text.
Console.WriteLine($"Your hand:   {string.Join(", ", playerHand)}");
Console.WriteLine($"Dealer hand: {string.Join(", ", dealerHand)}");
Console.WriteLine($"Cards left in the deck: {deck.Count}");


// A local function is a method written inside the top-level code. It
// can be called from anywhere in this file, even above where it's written.
//
// BuildDeck makes one card for every combination of suit and rank.
// The outer loop runs 4 times; for each suit the inner loop runs 13 times;
// so Add runs 4 x 13 = 52 times.
List<Card> BuildDeck()
{
    List<Card> cards = new List<Card>();
    foreach (string suit in suits)
    {
        foreach (string rank in ranks)
        {
            cards.Add(new Card(rank, suit));
        }
    }
    return cards;
}

// Shuffle the list in place using the Fisher-Yates shuffle.
//
// The idea: go from the last position down to the second. At each
// position i, pick a random position j from 0 to i (inclusive) and swap
// the two cards. Each card ends up in any position with equal chance.
//
// (Picking any j from the WHOLE list at every step looks just as good,
// but it isn't: some orders come up more often than others. Fisher-Yates
// is the standard, provably fair way.)
void Shuffle(List<Card> cards)
{
    for (int i = cards.Count - 1; i > 0; i--)
    {
        int j = rng.Next(i + 1);   // 0 to i
        // Swap cards[i] and cards[j]. This "tuple swap" does it in one line.
        (cards[i], cards[j]) = (cards[j], cards[i]);
    }
}

// Take the top card off the deck and return it.
// We treat the END of the list as the top of the deck, because removing
// the last item of a List is instant, while removing the first item
// makes every other item shuffle down one place.
Card Draw(List<Card> cards)
{
    Card top = cards[cards.Count - 1];
    cards.RemoveAt(cards.Count - 1);
    return top;
}
// ----------------------------------------------------------------------------


// ---- NEW IN STEP 2 ---------------------------------------------------------
// A record is a compact way to define a type that holds data. This one
// line gives Card two properties, Rank and Suit, and a constructor, so
// new Card("K", "Hearts") makes the King of Hearts.
//
// Type definitions like this must come AFTER all the top-level statements.
//
// We override ToString so that printing a Card shows "K of Hearts"
// instead of the default "Card { Rank = K, Suit = Hearts }".
record Card(string Rank, string Suit)
{
    public override string ToString() => $"{Rank} of {Suit}";
}
// ----------------------------------------------------------------------------

// We can deal cards, but we can't score them. What is a hand of
// "A of Spades, 6 of Hearts" worth: 7 or 17? Next step.
