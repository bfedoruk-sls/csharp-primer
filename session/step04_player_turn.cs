// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step04_player_turn.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 4 of 8. The player's turn: hit or stand
//              in a loop, reading input safely with string?.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 4 of 8: The player's turn
//
// Now the player gets to play. They see their two cards and ONE of the
// dealer's cards (the other is dealt face down). Then, again and again,
// they choose:
//   hit   take another card, hoping to get closer to 21
//   stand stop taking cards and keep the total they have
// If their total goes over 21 they "bust" and lose straight away.
//
// New ideas in this step:
//   - a while loop that runs until the player is done
//   - Console.ReadLine(), and why it can return null
//   - string? : a string that is allowed to be null
//   - cleaning input with .Trim().ToLower()
//   - bool variables to remember what happened
//
// Run it:
//   dotnet run step04_player_turn.cs

using System;
using System.Collections.Generic;

string[] ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
string[] suits = { "Spades", "Hearts", "Diamonds", "Clubs" };
Random rng = new Random(2026);

// List<Card> is a list that can only hold Cards. The <Card> part is called
// a type argument: List works with any type, and we say which one.
List<Card> deck = BuildDeck();
Shuffle(deck);

Console.WriteLine("Welcome to Blackjack!");

List<Card> playerHand = new List<Card>();
List<Card> dealerHand = new List<Card>();
playerHand.Add(Draw(deck));
dealerHand.Add(Draw(deck));
playerHand.Add(Draw(deck));
dealerHand.Add(Draw(deck));

// ---- NEW IN STEP 4 ---------------------------------------------------------
// The dealer's second card is face down, so the player only sees the first.
Console.WriteLine($"Dealer shows: {dealerHand[0]} and a face-down card");

bool playerBusted = false;

// Keep going until the player stands or busts. "while (true)" loops
// forever on purpose; the break statements below are the only ways out.
while (true)
{
    int total = HandValue(playerHand);
    Console.WriteLine($"Your hand:    {string.Join(", ", playerHand)}  (worth {total})");

    if (total > 21)
    {
        playerBusted = true;
        break;
    }
    if (total == 21)
    {
        Console.WriteLine("21! You stand automatically.");
        break;
    }

    Console.Write("Hit or stand? (h/s): ");

    // Console.ReadLine() returns the line the player typed. It returns
    // null if there's no more input at all (for example, the player
    // pressed Ctrl+Z on Windows or Ctrl+D on macOS/Linux). The ? in
    // string? says "this string might be null", and the compiler then
    // warns us if we use it without checking.
    string? input = Console.ReadLine();
    if (input == null)
    {
        Console.WriteLine();
        Console.WriteLine("No more input, so you stand.");
        break;
    }

    // Accept "H", " h ", "hit" and so on: trim spaces, make it lower case.
    string choice = input.Trim().ToLower();

    if (choice == "h" || choice == "hit")
    {
        Card card = Draw(deck);
        Console.WriteLine($"You draw the {card}.");
        playerHand.Add(card);
    }
    else if (choice == "s" || choice == "stand")
    {
        break;
    }
    else
    {
        Console.WriteLine("Please type h to hit or s to stand.");
    }
}

if (playerBusted)
{
    Console.WriteLine("Bust! You went over 21, so you lose.");
}
else
{
    Console.WriteLine($"You stand on {HandValue(playerHand)}.");
    Console.WriteLine("(The dealer's turn comes in the next step.)");
}
// ----------------------------------------------------------------------------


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

// The player can play, but the dealer just sits there. Next step: the
// dealer's turn, and finding out who won.
