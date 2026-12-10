// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step07_betting.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 7 of 8. Chips and betting: an Outcome
//              enum, tuples, int.TryParse and 3:2 payouts.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 7 of 8: Chips and betting
//
// Now there's something at stake. The player starts with 100 chips and
// bets before each hand:
//   win              you get your bet back, plus the same again
//   blackjack        you get your bet back, plus one and a half times it
//                    ("blackjack pays 3 to 2")
//   push (a tie)     you get your bet back
//   lose             the dealer keeps your bet
// The game ends when the player runs out of chips or decides to stop.
//
// New ideas in this step:
//   - enum: a type with a fixed set of named values
//   - tuples: returning two values from one method
//   - int.TryParse and "out": turning text into a number safely
//   - a switch expression over an enum
//   - integer division, and why 5 * 3 / 2 is 7, not 7.5
//   - the ?: conditional operator: pick one of two values
//
// Run it:
//   dotnet run step07_betting.cs

using System;
using System.Collections.Generic;

Random rng = new Random(2026);
Deck deck = new Deck(rng);

// ---- NEW IN STEP 7 ---------------------------------------------------------
const int StartingChips = 100;
int chips = StartingChips;

Console.WriteLine("Welcome to Blackjack!");
Console.WriteLine($"You start with {chips} chips. Blackjack pays 3 to 2.");

while (chips > 0)
{
    Console.WriteLine();
    Console.WriteLine($"You have {chips} chips.");
    int bet = AskForBet(chips);
    if (bet == 0)
    {
        break;   // the player chose to stop
    }

    Outcome outcome = PlayRound(deck);

    // How many chips the player gains (or loses, if negative).
    // A switch expression works on enums just as it did on strings.
    //
    // bet * 3 / 2 uses INTEGER division, because every value is an int:
    // the answer is rounded down to a whole number. A bet of 10 wins 15,
    // but a bet of 5 wins 7, not 7.5. Casinos round down too, which is why
    // blackjack players like to bet even amounts.
    int change = outcome switch
    {
        Outcome.PlayerBlackjack => bet * 3 / 2,
        Outcome.PlayerWins => bet,
        Outcome.Push => 0,
        Outcome.DealerWins => -bet,
        _ => 0   // never happens, but the compiler insists every value is covered
    };
    chips += change;

    if (change > 0) Console.WriteLine($"You win {change} chips.");
    else if (change < 0) Console.WriteLine($"You lose {-change} chips.");
    else Console.WriteLine("You get your bet back.");
}

Console.WriteLine();
if (chips == 0)
{
    Console.WriteLine("You're out of chips. Better luck next time!");
}
else
{
    int difference = chips - StartingChips;
    // condition ? a : b  gives a if the condition is true, otherwise b.
    string summary = difference >= 0 ? $"up {difference}" : $"down {-difference}";
    Console.WriteLine($"You leave with {chips} chips ({summary}). Thanks for playing!");
}
// ----------------------------------------------------------------------------


// ---- NEW IN STEP 7 ---------------------------------------------------------
// Ask how much to bet. Keeps asking until the answer is a whole number
// from 1 up to the chips the player has. Typing q (or running out of
// input) returns 0, which means "stop playing".
int AskForBet(int available)
{
    while (true)
    {
        Console.Write($"Your bet (1 to {available}, or q to quit): ");
        string? input = Console.ReadLine();
        if (input == null)
        {
            Console.WriteLine();
            return 0;
        }
        input = input.Trim().ToLower();
        if (input == "q" || input == "quit")
        {
            return 0;
        }

        // int.Parse crashes if the text isn't a number. int.TryParse
        // doesn't: it returns true or false to say whether it worked, and
        // hands back the number through an "out" parameter. "out int bet"
        // declares a new variable bet right there in the call.
        if (!int.TryParse(input, out int bet))
        {
            Console.WriteLine("Please type a whole number.");
        }
        else if (bet < 1 || bet > available)
        {
            Console.WriteLine($"Your bet must be between 1 and {available}.");
        }
        else
        {
            return bet;
        }
    }
}
// ----------------------------------------------------------------------------


// One round of Blackjack.
// ---- CHANGED IN STEP 7: it now RETURNS how the round went, so the
// betting code can pay out. (It used to return nothing: void.)
Outcome PlayRound(Deck deck)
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

    // ---- CHANGED IN STEP 7 -------------------------------------------------
    // DecideOutcome gives back two things at once, as a tuple: the
    // outcome (for the betting code) and a sentence (for the player).
    (Outcome outcome, string message) = DecideOutcome(player, dealer);
    Console.WriteLine(message);
    return outcome;
    // ------------------------------------------------------------------------
}

// ---- CHANGED IN STEP 7 -----------------------------------------------------
// The same checks as before, but each result now comes with an Outcome.
// The return type (Outcome, string) is a tuple: two values travelling
// together. "return (Outcome.Push, "...")" builds one.
(Outcome, string) DecideOutcome(Hand player, Hand dealer)
{
    if (player.IsBlackjack && dealer.IsBlackjack)
        return (Outcome.Push, "You both have blackjack. It's a push.");
    else if (player.IsBlackjack)
        return (Outcome.PlayerBlackjack, "Blackjack!");
    else if (dealer.IsBlackjack)
        return (Outcome.DealerWins, "The dealer has blackjack.");
    else if (player.IsBust)
        return (Outcome.DealerWins, "Bust! You went over 21.");
    else if (dealer.IsBust)
        return (Outcome.PlayerWins, "The dealer busts!");
    else if (player.Value > dealer.Value)
        return (Outcome.PlayerWins, $"{player.Value} beats {dealer.Value}.");
    else if (player.Value < dealer.Value)
        return (Outcome.DealerWins, $"{dealer.Value} beats {player.Value}.");
    else
        return (Outcome.Push, $"You both have {player.Value}. It's a push.");
}
// ----------------------------------------------------------------------------


record Card(string Rank, string Suit)
{
    public override string ToString() => $"{Rank} of {Suit}";
}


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


// ---- NEW IN STEP 7 ---------------------------------------------------------
// An enum is a type with a fixed list of named values. An Outcome can only
// ever be one of these four, so a typo like Outcome.PlayerWon is caught by
// the compiler, where a typo in a string like "player won" would not be.
enum Outcome
{
    PlayerBlackjack,
    PlayerWins,
    Push,
    DealerWins
}
// ----------------------------------------------------------------------------

// The game works and it's a real game of Blackjack. Last step: polish.
// Card symbols, red and black suits, doubling down, and a fresh shuffle
// every time you run it.
