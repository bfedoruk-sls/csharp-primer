// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step06_classes.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 6 of 8. Refactors into Deck and Hand
//              classes with private data, and adds play
//              again.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 6 of 8: Tidying up with classes, and playing again
//
// Step 5 plays a full round, but look at how it's built: the deck is a
// loose List<Card>, the hands are loose List<Card>s, and functions like
// Draw, HandValue and IsBlackjack float around separately. Nothing stops a
// line of code from doing something silly, like adding a card to the deck
// twice, or removing a card from the middle of a hand.
//
// A class bundles some data together with the methods that work on it,
// and can hide the data so the only way to change it is through those
// methods. In this step we make two classes:
//
//   Deck  holds the cards. You can Draw() from it. That's all. It shuffles
//         itself when it's made, and again when it runs low.
//   Hand  holds one player's cards. You can Add() a card, and ask for its
//         Value, whether it IsBust, and whether it IsBlackjack.
//
// The game plays exactly the same as step 5, except that because the deck
// now looks after itself, it's easy to play round after round.
//
// New ideas in this step:
//   - classes, fields, constructors and methods
//   - private vs public: hiding data behind methods ("encapsulation")
//   - properties, including "expression-bodied" ones with =>
//   - readonly fields
//   - the same Random being shared by passing it in
//   - a "play again?" loop around the whole round
//
// Run it:
//   dotnet run step06_classes.cs

using System;
using System.Collections.Generic;

Random rng = new Random(2026);

// ---- CHANGED IN STEP 6 -----------------------------------------------------
// One deck for the whole session. It shuffles itself as it's made.
Deck deck = new Deck(rng);

Console.WriteLine("Welcome to Blackjack!");

// The whole round now lives in PlayRound(). This loop plays rounds until
// the player says no.
do
{
    PlayRound(deck);
} while (AskYesNo("Play another hand? (y/n): "));

Console.WriteLine("Thanks for playing!");
// ----------------------------------------------------------------------------


// ---- CHANGED IN STEP 6 -----------------------------------------------------
// One round of Blackjack. This is step 5's code, moved into a method and
// rewritten to use Deck and Hand. Compare the two: it reads more like the
// rules of the game, because the details are inside the classes.
void PlayRound(Deck deck)
{
    Console.WriteLine();
    Hand player = new Hand();
    Hand dealer = new Hand();
    player.Add(deck.Draw());
    dealer.Add(deck.Draw());
    player.Add(deck.Draw());
    dealer.Add(deck.Draw());

    Console.WriteLine($"Dealer shows: {dealer.FirstCard} and a face-down card");

    bool someoneHasBlackjack = player.IsBlackjack || dealer.IsBlackjack;

    // The player's turn.
    while (!someoneHasBlackjack)
    {
        Console.WriteLine($"Your hand:    {player}");
        if (player.IsBust || player.Value == 21)
        {
            break;
        }

        Console.Write("Hit or stand? (h/s): ");
        string? input = Console.ReadLine();
        if (input == null)
        {
            Console.WriteLine();
            break;   // no more input: stand
        }

        string choice = input.Trim().ToLower();
        if (choice == "h" || choice == "hit")
        {
            Card card = deck.Draw();
            Console.WriteLine($"You draw the {card}.");
            player.Add(card);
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

    // The dealer's turn.
    Console.WriteLine();
    Console.WriteLine($"Dealer turns over the face-down card: {dealer.SecondCard}.");
    if (!player.IsBust && !someoneHasBlackjack)
    {
        while (dealer.Value < 17)
        {
            Card card = deck.Draw();
            Console.WriteLine($"Dealer draws the {card}.");
            dealer.Add(card);
        }
    }

    Console.WriteLine($"Dealer hand:  {dealer}");
    Console.WriteLine($"Your hand:    {player}");
    Console.WriteLine();
    Console.WriteLine(DecideResult(player, dealer));
}

string DecideResult(Hand player, Hand dealer)
{
    if (player.IsBlackjack && dealer.IsBlackjack)
        return "You both have blackjack. It's a push.";
    else if (player.IsBlackjack)
        return "Blackjack! You win.";
    else if (dealer.IsBlackjack)
        return "The dealer has blackjack. You lose.";
    else if (player.IsBust)
        return "Bust! You went over 21, so you lose.";
    else if (dealer.IsBust)
        return "The dealer busts. You win!";
    else if (player.Value > dealer.Value)
        return $"{player.Value} beats {dealer.Value}. You win!";
    else if (player.Value < dealer.Value)
        return $"{dealer.Value} beats {player.Value}. You lose.";
    else
        return $"You both have {player.Value}. It's a push.";
}
// ----------------------------------------------------------------------------


// ---- NEW IN STEP 6 ---------------------------------------------------------
// Ask a yes/no question until the answer is y or n. Returns true for yes.
// If the input runs out (null), we treat that as no.
bool AskYesNo(string question)
{
    while (true)
    {
        Console.Write(question);
        string? input = Console.ReadLine();
        if (input == null)
        {
            Console.WriteLine();
            return false;
        }
        string answer = input.Trim().ToLower();
        if (answer == "y" || answer == "yes") return true;
        if (answer == "n" || answer == "no") return false;
        Console.WriteLine("Please type y or n.");
    }
}
// ----------------------------------------------------------------------------


record Card(string Rank, string Suit)
{
    public override string ToString() => $"{Rank} of {Suit}";
}


// ---- NEW IN STEP 6 ---------------------------------------------------------
// A Deck of cards that shuffles itself and deals from the top.
class Deck
{
    // These are fields: variables that belong to each Deck object.
    // private means only code INSIDE this class can touch them. Code
    // outside can't reach into the list and rearrange it; it can only
    // call Draw(). readonly means the field is set once (in the
    // constructor) and never pointed at a different list or Random.
    private readonly List<Card> cards = new List<Card>();
    private readonly Random rng;

    // static means the arrays belong to the Deck class itself, shared by
    // every deck, rather than each deck having its own copy.
    private static readonly string[] Ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
    private static readonly string[] Suits = { "Spades", "Hearts", "Diamonds", "Clubs" };

    // When the deck gets this low, put all the cards back and shuffle,
    // so a long session never runs out of cards mid-round.
    private const int ReshuffleBelow = 15;

    // The constructor runs once, when someone writes new Deck(rng).
    // We pass the Random in, rather than making a new one here, so the
    // whole program shares one random sequence.
    public Deck(Random rng)
    {
        this.rng = rng;   // "this.rng" is the field; "rng" is the parameter
        Refill();
    }

    // A property: it looks like a variable from outside (deck.Count), but
    // runs code to get its value. "=> cards.Count" is shorthand for
    // "get { return cards.Count; }".
    public int Count => cards.Count;

    public Card Draw()
    {
        if (cards.Count < ReshuffleBelow)
        {
            Console.WriteLine("(Shuffling a fresh deck.)");
            Refill();
        }
        Card top = cards[cards.Count - 1];
        cards.RemoveAt(cards.Count - 1);
        return top;
    }

    // Put all 52 cards back and shuffle them (Fisher-Yates, as in step 2).
    private void Refill()
    {
        cards.Clear();
        foreach (string suit in Suits)
        {
            foreach (string rank in Ranks)
            {
                cards.Add(new Card(rank, suit));
            }
        }
        for (int i = cards.Count - 1; i > 0; i--)
        {
            int j = rng.Next(i + 1);
            (cards[i], cards[j]) = (cards[j], cards[i]);
        }
    }
}


// One player's (or the dealer's) hand of cards.
class Hand
{
    private readonly List<Card> cards = new List<Card>();

    public void Add(Card card)
    {
        cards.Add(card);
    }

    public Card FirstCard => cards[0];
    public Card SecondCard => cards[1];

    // The best value of the hand, exactly as in step 3. Because it's a
    // property, every caller writes player.Value and gets an up-to-date
    // answer, worked out from the cards right now.
    public int Value
    {
        get
        {
            int total = 0;
            int acesCountedAsEleven = 0;
            foreach (Card card in cards)
            {
                total += CardValue(card);
                if (card.Rank == "A") acesCountedAsEleven++;
            }
            while (total > 21 && acesCountedAsEleven > 0)
            {
                total -= 10;
                acesCountedAsEleven--;
            }
            return total;
        }
    }

    public bool IsBust => Value > 21;
    public bool IsBlackjack => cards.Count == 2 && Value == 21;

    // Printing a Hand shows its cards and its value.
    public override string ToString() => $"{string.Join(", ", cards)}  (worth {Value})";

    // private static: a helper only this class uses, and it doesn't need
    // any particular hand's data, just the card it's given.
    private static int CardValue(Card card)
    {
        return card.Rank switch
        {
            "A" => 11,
            "J" or "Q" or "K" => 10,
            _ => int.Parse(card.Rank)
        };
    }
}
// ----------------------------------------------------------------------------

// Playing round after round is more fun with something at stake.
// Next step: chips and betting.
