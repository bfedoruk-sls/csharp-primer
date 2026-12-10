![Banner](banner.png)

# C&P Primers: C#, Building Blackjack

In this primer, students build a working terminal Blackjack game in C#, one piece at a time. Each step adds a single new idea to a program that already works. By the end, they've used arrays, lists, records, classes, enums, tuples and switch expressions, each for a real reason, and they have a game they can play and share.

## What's in the folder

```
csharp-primer-blackjack/
├── README.md                             ← this file
├── LICENSE
├── session/                              ← what we build together, live
│   ├── step01_draw_a_card.cs             two random cards
│   ├── step02_deck.cs                    a real 52-card deck, shuffled
│   ├── step03_hand_value.cs              scoring a hand; Aces as 11 or 1
│   ├── step04_player_turn.cs             hit or stand
│   ├── step05_dealer_turn.cs             the dealer plays; who wins
│   ├── step06_classes.cs                 Deck and Hand classes; play again
│   ├── step07_betting.cs                 chips, bets and payouts
│   └── step08_blackjack.cs               the finished game
└── reference/                            ← for students to read on their own
    ├── ref01_basics_and_io.cs            types, var, conversions, interpolation, input
    ├── ref02_control_flow.cs             if/else, switch, loops, break/continue
    ├── ref03_methods.cs                  parameters, return, tuples, out, params, ref
    ├── ref04_collections.cs              arrays, List<T>, Dictionary, HashSet, LINQ
    └── ref05_classes_records_enums.cs    classes, properties, static, records, enums, null
```

**Session files** are complete programs. Each one runs on its own, and each is the previous step plus one new idea. New code is marked with `---- NEW IN STEP N ----` or `CHANGED IN STEP N` comments, so students can see exactly what changed, and anyone who falls behind can jump in by opening the next file.

**Reference files** are not taught during the session. They cover the C# basics the build relies on, so the session can stay focused on the game. Point students to them when a question is about syntax rather than the game ("what does `out int bet` mean?" → ref03, section 3). Each one runs, and a couple of sections ask for input so students can try things.

## How to run

Every file is a single C# program written with top-level statements, with no other files and no packages.

**With .NET 10 or newer**, run a file directly:

```
dotnet run step01_draw_a_card.cs
```

**With .NET 8 or 9, or in Visual Studio**, make one console project and reuse it for every step:

```
dotnet new console -o BlackjackSession
```

Then replace everything in `BlackjackSession/Program.cs` with the step you're on, and run `dotnet run` inside that folder. In Visual Studio, create a Console App and paste each step into `Program.cs` the same way.

Every file compiles with no warnings on .NET 8, with nullable checking on (the default for new projects).

**Suit symbols and colour (step 8).** Step 8 shows cards as `K♥` and `7♠`, with hearts and diamonds in red. This works in Windows Terminal, PowerShell, macOS Terminal and the VS Code and Visual Studio consoles. If a student's console shows `?` instead of the symbols, they can set `Card.UseSymbols = false;` near the top of the file to get "K of Hearts" instead.

## Running the session

The steps fit a 90-minute session. If time is short, steps 7 and 8 work well as take-home extensions, because step 6 already plays as many hands of Blackjack as you like.

| Step | Time | The game gains... | The C# idea that makes it possible |
|---|---|---|---|
| 1 | 8 min | two random cards | top-level statements, arrays, `Random`, `var`, `$"..."` |
| 2 | 12 min | a real deck | `record`, `List<T>`, nested `foreach`, local functions, Fisher-Yates |
| 3 | 12 min | the value of a hand | switch expressions, `or` patterns, `int.Parse`, `params` |
| 4 | 12 min | a player who can hit or stand | `while` loops, `Console.ReadLine()`, `string?` and null |
| 5 | 10 min | a dealer, and a winner | methods returning `bool` and `string`, `&&` `\|\|` `!`, order of checks |
| 6 | 14 min | tidy code, and play again | classes, `private`/`public`, properties, constructors, `do`-`while` |
| 7 | 12 min | chips and betting | `enum`, tuples, `int.TryParse` with `out`, integer division, `?:` |
| 8 | 10 min | the real-game feel | console colour, UTF-8 symbols, `static`, `IReadOnlyList<T>`, named tuples |

### Points to slow down on

- **Step 1 ends on a problem, on purpose.** Two random picks can give the same card twice. Ask the room what's wrong with that before showing step 2.
- **Step 2: why Fisher-Yates.** "Swap each card with any random card" looks fair but isn't: some orders come up more often. Fisher-Yates only swaps with positions not yet fixed. It's a good moment to say that "looks random" and "is fair" are different things. Dealing from the end of the list, not the front, is also worth a sentence: removing the last item of a `List` is instant.
- **Step 3 is the heart of the primer.** Count every Ace as 11, then turn Aces into 1s, one at a time, only while the total is over 21. Work through the examples the step prints: A + 6 is 17, A + 6 + 10 is still 17, and A + A + 9 is 21. Ask why you'd never need to turn an Ace back from 1 to 11.
- **Step 4: `string?`.** `Console.ReadLine()` returns `null` when input ends, and the compiler makes you deal with it. This is C#'s nullable checking at work, and it prevents the most common crash in the language. Every input loop in the rest of the build handles `null`.
- **Step 5: order of checks.** In `DecideResult`, the player busting is checked before the dealer busting. If you bust, you lose, whatever the dealer has. Ask what goes wrong if the two checks are swapped.
- **Step 6: same game, better code.** Run step 5 and step 6 side by side: the first hand is identical, because the deck is built and shuffled the same way. That's the point of a refactor: the behaviour doesn't change, but now `Deck` and `Hand` protect their own data, and playing again is easy.
- **Step 7: integer division.** `bet * 3 / 2` with a bet of 5 pays 7, not 7.5, because every value is an `int`. Real casinos round down too.
- **Step 8: colour has to be written in pieces.** A single `WriteLine` can't be half red, so `ShowHand` writes card by card, setting and resetting the colour around each red card.

### A note on the fixed seed

Steps 1 to 7 use `new Random(2026)`, so every run deals the same cards, which makes demonstrations predictable. From step 4 on, the first hand deals you the 9 of Spades and 7 of Clubs, a total of 16, with the dealer showing the 2 of Hearts. Hitting draws the 5 of Clubs for 21. From step 5 on, you can play it out: **standing loses** (the dealer draws to 17), and **hitting gives a push**, because the dealer happens to draw to 21 as well. That makes a good "should you hit on 16?" discussion. Step 8 drops the seed, so every game is different.

A seeded `System.Random` should give the same sequence on any modern version of .NET, so students should see the same cards you do. If a student's cards differ, the lesson still works; only the demonstration hand changes.

## Rules used

The game uses common casino rules, simplified for teaching: one deck, reshuffled when fewer than 15 cards remain; the dealer stands on all 17s; blackjack pays 3 to 2 (rounded down to whole chips); the dealer checks for blackjack before the player acts; doubling down is allowed on any first two cards. There's no splitting or insurance; both are stretch goals.

## Stretch goals for students

These are listed roughly from easiest to hardest.

1. **A hint.** Before each decision, print a suggestion: hit below 12, stand on 17 or more, and so on. Then look up a full "basic strategy" chart and use the dealer's visible card as well.
2. **Dealer hits soft 17.** Many casinos make the dealer hit A + 6. Add a `Hand.IsSoft` property and a setting for this rule.
3. **A shoe.** Real casinos deal from six decks shuffled together. Let `Deck` take the number of decks in its constructor.
4. **Insurance.** When the dealer shows an Ace, offer a side bet of half the original bet that pays 2 to 1 if the dealer has blackjack.
5. **Save the bankroll.** Write the player's chips and stats to a file with `System.IO.File`, and load them next time.
6. **Splitting pairs.** If the first two cards have the same rank, let the player split them into two hands with a bet each. This means a player can have more than one `Hand`, which changes `PlayRound` quite a bit.
7. **Simulate a million hands.** Write a computer player that follows a fixed strategy and plays a million hands without printing them. How much does the house win per 100 chips bet? (With good strategy, it should be under 1 chip.)
