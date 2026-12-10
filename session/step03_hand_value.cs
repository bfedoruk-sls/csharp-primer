// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step03_hand_value.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 3 of 8. Scores a hand, counting each Ace
//              as 11 or 1, with a switch expression and a
//              while loop.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 3 of 8: What is a hand worth?
//
// In Blackjack:
//   - number cards (2 to 10) are worth their number,
//   - J, Q and K are worth 10, and
//   - an Ace is worth 11 OR 1, whichever is better for you.
//
// The Ace is the interesting part. A + 6 is "soft 17": 17 if the Ace is
// 11, but if you take another card and it's a 10, the Ace quietly becomes
// 1 and you have 17 instead of 27. Two Aces can't both be 11 (that's 22),
// so A + A is 12.
//
// The trick: count every Ace as 11 to start with. Then, while the total
// is over 21 and there's still an Ace counted as 11, turn one of them
// into a 1 (take away 10). That always finds the best total.
//
// New ideas in this step:
//   - switch expressions: pick a value based on several cases
//   - the "or" pattern in a switch: "J" or "Q" or "K"
//   - int.Parse to turn text like "7" into the number 7
//   - a while loop that fixes up an answer step by step
//   - methods that take a list and return a number
//   - params, for a method that takes any number of arguments
//
// Run it:
//   dotnet run step03_hand_value.cs

using System;
using System.Collections.Generic;

string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
string[] suits = { "Spades", "Hearts", "Diamonds", "Clubs" };
Random rng = new Random(2026);

// List<Card> is a list that can only hold Cards. The <Card> part is called
// a type argument: List works with any type, and we say which one.
List<Card> deck = BuildDeck();
Shuffle(deck);

// ---- NEW IN STEP 3 ---------------------------------------------------------
// Check HandValue on some hands where we already know the right answer,
// especially the tricky ones with Aces.
Console.WriteLine("Checking some hands:");
ShowExample(new Card("K", "Spades"), new Card("7", "Hearts"));              // 17
ShowExample(new Card("A", "Spades"), new Card("K", "Hearts"));              // 21
ShowExample(new Card("A", "Spades"), new Card("6", "Hearts"));              // 17 (soft)
ShowExample(new Card("A", "Spades"), new Card("6", "Hearts"), new Card("10", "Clubs")); // 17
ShowExample(new Card("A", "Spades"), new Card("A", "Hearts"));              // 12
ShowExample(new Card("A", "Spades"), new Card("A", "Hearts"), new Card("9", "Clubs"));  // 21
ShowExample(new Card("K", "Spades"), new Card("Q", "Hearts"), new Card("5", "Clubs"));  // 25, bust
Console.WriteLine();
// ----------------------------------------------------------------------------

Console.WriteLine("Welcome to Blackjack!");

List<Card> playerHand = new List<Card>();
List<Card> dealerHand = new List<Card>();
playerHand.Add(Draw(deck));
dealerHand.Add(Draw(deck));
playerHand.Add(Draw(deck));
dealerHand.Add(Draw(deck));

// ---- CHANGED IN STEP 3 -----------------------------------------------------
// Each hand now shows its value too.
Console.WriteLine($"Your hand:   {string.Join(", ", playerHand)}  (worth {HandValue(playerHand)})");
Console.WriteLine($"Dealer hand: {string.Join(", ", dealerHand)}  (worth {HandValue(dealerHand)})");
// ----------------------------------------------------------------------------


// ---- NEW IN STEP 3 ---------------------------------------------------------
// The value of one card, counting an Ace as 11 for now.
//
// A switch expression checks the value against each case from the top
// and gives back the result of the first one that matches:
//   "A"                ->  11
//   "J" or "Q" or "K"  ->  10
//   _ (anything else)  ->  the number written on the card
// int.Parse("7") turns the text "7" into the number 7. It's safe here,
// because by that line the rank can only be "2" to "10".
int CardValue(Card card)
{
    return card.Rank switch
    {
        "A" => 11,
        "J" or "Q" or "K" => 10,
        _ => int.Parse(card.Rank)
    };
}

// The best value of a whole hand.
int HandValue(List<Card> hand)
{
    int total = 0;
    int acesCountedAsEleven = 0;

    foreach (Card card in hand)
    {
        total += CardValue(card);
        if (card.Rank == "A")
        {
            acesCountedAsEleven++;
        }
    }

    // Too high? Turn Aces from 11 into 1, one at a time, only as many
    // as we need. Each one takes 10 off the total.
    while (total > 21 && acesCountedAsEleven > 0)
    {
        total -= 10;
        acesCountedAsEleven--;
    }

    return total;
}

// Print a hand and its value. "params Card[] cards" lets us call this
// with any number of cards, separated by commas, and they arrive as an
// array. new List<Card>(cards) copies them into a list for HandValue.
// In {...,-40}, the ,-40 pads the text to 40 characters, lined up on the
// left, so all the = signs line up in a column.
void ShowExample(params Card[] cards)
{
    List<Card> hand = new List<Card>(cards);
    Console.WriteLine($"  {string.Join(" + ", hand),-40} = {HandValue(hand)}");
}
// ----------------------------------------------------------------------------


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

// We can deal and score hands. But nobody gets to DO anything yet.
// Next step: the player's turn, hit or stand.
