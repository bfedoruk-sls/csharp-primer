// ===========================================================
// Ontario Tech University | Student Learning Support (SLS)
// Teaching and Learning Centre · Coding and Programming
// -----------------------------------------------------------
// File:        step08_blackjack.cs
// Topic:       Building Blackjack in C# (C&P Primers)
// Description: Step 8 of 8. The finished game: suit symbols
//              in colour, doubling down and session stats.
// Author:      Benjamin D. Fedoruk
// Contact:     Benjamin.Fedoruk@ontariotechu.ca
// Created:     2026-12-10
// License:     SPDX-License-Identifier: MIT  (see LICENSE)
//
// This is a learning resource, not an assignment solution.
// Do not submit it, or adapt it and submit it, as your own work.
// ===========================================================

// C&P Primers: C# Capstone, Building Blackjack
// STEP 8 of 8: The finished game
//
// Step 7 is a complete game of Blackjack. This step adds the polish that
// makes it feel like the real thing:
//
//   - a different shuffle every time you run it (no more fixed seed)
//   - cards shown with suit symbols, like K♥ and 7♠, in red and black
//   - the dealer's face-down card shown as [??] until it's turned over
//   - doubling down: on your first two cards, double your bet, take
//     exactly one more card, and stand
//   - a summary of your session when you leave
//
// New ideas in this step:
//   - Console.ForegroundColor and Console.ResetColor
//   - Console.OutputEncoding, so symbols like ♥ print properly
//   - static properties: one setting shared by every Card
//   - IReadOnlyList<T>: letting other code SEE a list without changing it
//   - returning a named tuple, (Outcome Outcome, bool Doubled)
//   - a small class just for keeping score
//
// Run it:
//   dotnet run step08_blackjack.cs
//
// If the suit symbols show up as ? or strange characters in your
// terminal, set Card.UseSymbols to false just below.

using System;
using System.Collections.Generic;
using System.Text;

// ---- NEW IN STEP 8 ---------------------------------------------------------
// Tell the console we're sending it UTF-8 text, so ♠ ♥ ♦ ♣ display
// properly. (Most terminals already expect this; older Windows ones don't.)
Console.OutputEncoding = Encoding.UTF8;

// Show cards as "K♥" (true) or as "K of Hearts" (false).
Card.UseSymbols = true;

// No seed this time, so every game is shuffled differently. To replay the
// same game (handy when testing), put a number back: new Random(2026).
Random rng = new Random();
// ----------------------------------------------------------------------------

Deck deck = new Deck(rng);

const int StartingChips = 100;
int chips = StartingChips;

// ---- NEW IN STEP 8 ---------------------------------------------------------
Stats stats = new Stats(chips);

Console.WriteLine("Welcome to Blackjack!");
Console.WriteLine("Get closer to 21 than the dealer without going over.");
Console.WriteLine("  Aces count 1 or 11. Picture cards count 10.");
Console.WriteLine("  Blackjack (an Ace and a 10-card) pays 3 to 2.");
Console.WriteLine("  The dealer draws to 16 and stands on 17.");
Console.WriteLine("  On your first two cards you may double down: double your bet,");
Console.WriteLine("  take one more card, and stand.");
Console.WriteLine($"You start with {chips} chips.");
// ----------------------------------------------------------------------------

while (chips > 0)
{
    Console.WriteLine();
    Console.WriteLine($"You have {chips} chips.");
    int bet = AskForBet(chips);
    if (bet == 0)
    {
        break;
    }

    // ---- CHANGED IN STEP 8 -------------------------------------------------
    // The player may double down only if they can afford to cover twice
    // their bet. PlayRound tells us whether they did.
    bool canDouble = chips >= bet * 2;
    (Outcome outcome, bool doubled) = PlayRound(deck, canDouble);
    if (doubled)
    {
        bet *= 2;
    }
    // ------------------------------------------------------------------------

    int change = outcome switch
    {
        Outcome.PlayerBlackjack => bet * 3 / 2,
        Outcome.PlayerWins => bet,
        Outcome.Push => 0,
        Outcome.DealerWins => -bet,
        _ => 0
    };
    chips += change;
    stats.Record(outcome, chips);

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
    string summary = difference >= 0 ? $"up {difference}" : $"down {-difference}";
    Console.WriteLine($"You leave with {chips} chips ({summary}).");
}
// ---- NEW IN STEP 8 ---------------------------------------------------------
stats.Show();
Console.WriteLine("Thanks for playing!");
// ----------------------------------------------------------------------------


// One round of Blackjack. Returns the outcome, and whether the player
// doubled down.
// ---- CHANGED IN STEP 8: the tuple has NAMES, so callers could also
// write result.Outcome and result.Doubled.
(Outcome Outcome, bool Doubled) PlayRound(Deck deck, bool canDouble)
{
    Console.WriteLine();
    Hand player = new Hand();
    Hand dealer = new Hand();
    player.Add(deck.Draw());
    dealer.Add(deck.Draw());
    player.Add(deck.Draw());
    dealer.Add(deck.Draw());

    bool doubled = false;
    bool someoneHasBlackjack = player.IsBlackjack || dealer.IsBlackjack;

    // ---- CHANGED IN STEP 8: hands are drawn by ShowHand, in colour.
    ShowHand("Dealer", dealer, hideSecondCard: true);

    while (!someoneHasBlackjack)
    {
        ShowHand("You", player);
        if (player.IsBust || player.Value == 21)
        {
            break;
        }

        // ---- NEW IN STEP 8 -------------------------------------------------
        // Doubling down is only allowed as your FIRST decision.
        bool doubleAllowed = canDouble && player.Cards.Count == 2;
        Console.Write(doubleAllowed ? "Hit, stand or double? (h/s/d): " : "Hit or stand? (h/s): ");
        // --------------------------------------------------------------------

        string? input = Console.ReadLine();
        if (input == null)
        {
            Console.WriteLine();
            break;
        }

        string choice = input.Trim().ToLower();
        if (choice == "h" || choice == "hit")
        {
            Card card = deck.Draw();
            Console.WriteLine($"You draw {card}.");
            player.Add(card);
        }
        else if (choice == "s" || choice == "stand")
        {
            break;
        }
        // ---- NEW IN STEP 8 -------------------------------------------------
        else if (doubleAllowed && (choice == "d" || choice == "double"))
        {
            doubled = true;
            Card card = deck.Draw();
            Console.WriteLine($"You double your bet and draw {card}.");
            player.Add(card);
            ShowHand("You", player);
            break;   // after doubling, you must stand
        }
        // --------------------------------------------------------------------
        else
        {
            Console.WriteLine(doubleAllowed ? "Please type h, s or d." : "Please type h to hit or s to stand.");
        }
    }

    Console.WriteLine();
    Console.WriteLine($"Dealer turns over the face-down card: {dealer.Cards[1]}.");
    if (!player.IsBust && !someoneHasBlackjack)
    {
        while (dealer.Value < 17)
        {
            Card card = deck.Draw();
            Console.WriteLine($"Dealer draws {card}.");
            dealer.Add(card);
        }
    }

    ShowHand("Dealer", dealer);
    ShowHand("You", player);
    Console.WriteLine();

    (Outcome outcome, string message) = DecideOutcome(player, dealer);
    Console.WriteLine(message);
    return (outcome, doubled);
}


// ---- NEW IN STEP 8 ---------------------------------------------------------
// Print a hand on one line, with hearts and diamonds in red.
//
// A whole line can't be partly red using one Console.WriteLine, so we
// write the line in pieces with Console.Write, switching colour before
// each red card and resetting it straight after.
//
// "bool hideSecondCard = false" is an optional parameter: callers can
// leave it out, and it's false. The call above writes
// hideSecondCard: true, naming the argument so the call explains itself.
void ShowHand(string label, Hand hand, bool hideSecondCard = false)
{
    Console.Write($"{label + ":",-8}");
    for (int i = 0; i < hand.Cards.Count; i++)
    {
        Card card = hand.Cards[i];
        if (hideSecondCard && i == 1)
        {
            Console.Write("[??] ");
            continue;
        }
        if (card.IsRed)
        {
            Console.ForegroundColor = ConsoleColor.Red;
        }
        Console.Write(card);
        Console.ResetColor();
        Console.Write(" ");
    }
    // Only show the total when every card is face up.
    Console.WriteLine(hideSecondCard ? "" : $" (worth {hand.Value})");
}
// ----------------------------------------------------------------------------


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


record Card(string Rank, string Suit)
{
    // ---- NEW IN STEP 8 -----------------------------------------------------
    // static: ONE setting that belongs to the Card type, not a separate
    // copy inside every card. Changing Card.UseSymbols changes how every
    // card prints.
    public static bool UseSymbols { get; set; } = true;

    public bool IsRed => Suit == "Hearts" || Suit == "Diamonds";

    public string Symbol => Suit switch
    {
        "Spades" => "♠",
        "Hearts" => "♥",
        "Diamonds" => "♦",
        _ => "♣"
    };

    public override string ToString() => UseSymbols ? $"{Rank}{Symbol}" : $"{Rank} of {Suit}";
    // ------------------------------------------------------------------------
}


class Deck
{
    private readonly List<Card> cards = new List<Card>();
    private readonly Random rng;
    private static readonly string[] Ranks = { "A", "2", "3", "4", "5", "6", "7", "8", "9", "10", "J", "Q", "K" };
    private static readonly string[] Suits = { "Spades", "Hearts", "Diamonds", "Clubs" };
    private const int ReshuffleBelow = 15;

    public Deck(Random rng)
    {
        this.rng = rng;
        Refill();
    }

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


class Hand
{
    private readonly List<Card> cards = new List<Card>();

    // ---- CHANGED IN STEP 8 -------------------------------------------------
    // ShowHand needs to go through the cards one by one. IReadOnlyList
    // lets outside code read the cards (Count, [index], foreach) but not
    // Add, Remove or change them. The list itself stays private.
    // (This replaces FirstCard and SecondCard from step 6.)
    public IReadOnlyList<Card> Cards => cards;
    // ------------------------------------------------------------------------

    public void Add(Card card)
    {
        cards.Add(card);
    }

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

    public override string ToString() => $"{string.Join(" ", cards)}  (worth {Value})";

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


// ---- NEW IN STEP 8 ---------------------------------------------------------
// Keeps score across the whole session. Its properties have a public
// "get" but a private "set": anyone can READ HandsPlayed, but only the
// Stats class itself can change it, through Record().
class Stats
{
    public int HandsPlayed { get; private set; }
    public int Wins { get; private set; }
    public int Blackjacks { get; private set; }
    public int Pushes { get; private set; }
    public int Losses { get; private set; }
    public int MostChips { get; private set; }

    // The constructor: start "most chips" at what the player starts with.
    public Stats(int startingChips)
    {
        MostChips = startingChips;
    }

    public void Record(Outcome outcome, int chipsNow)
    {
        HandsPlayed++;
        switch (outcome)
        {
            case Outcome.PlayerBlackjack:
                Blackjacks++;
                Wins++;
                break;
            case Outcome.PlayerWins:
                Wins++;
                break;
            case Outcome.Push:
                Pushes++;
                break;
            case Outcome.DealerWins:
                Losses++;
                break;
        }
        // Math.Max gives the larger of two numbers.
        MostChips = Math.Max(MostChips, chipsNow);
    }

    public void Show()
    {
        if (HandsPlayed == 0)
        {
            return;
        }
        Console.WriteLine($"Hands played: {HandsPlayed}");
        Console.WriteLine($"  won {Wins} (including {Blackjacks} blackjack{(Blackjacks == 1 ? "" : "s")}), " +
                          $"pushed {Pushes}, lost {Losses}");
        Console.WriteLine($"  most chips at any point: {MostChips}");
    }
}
// ----------------------------------------------------------------------------


enum Outcome
{
    PlayerBlackjack,
    PlayerWins,
    Push,
    DealerWins
}
