## Pattern

A game where every move is forced. Count the moves, then check whether the count is odd or even.

## Key insight

Only one big coin (75) and four small ones (10) make 115. So every turn takes the same coins, and the number of turns is fixed before play starts.

## Questions that lead there

1. Show `question`. Which coins could Alice take to make exactly 115?
2. Could she do it with no big coin? With two?
3. So how much choice does a player have on a turn? What does "play as well as they can" change?
4. How would you find the winner by just playing? Show `turn-by-turn`, then step through it.
5. When the loop stops, is the player to move the winner or the loser?
6. Every step took the same coins. Show `rows-of-turns` with the coins in rows. How many turns will there be? Then show the full rows.
7. Which of the two numbers decides, and why the smaller one?
8. Who takes the last turn if there is one turn? Two? Three? Then show the winner.
9. What if there are no turns at all?

## Traps

- **Counting only the big coins.** Ask which kind runs out first. Let them run `two-gold-four-silver`.
- **Counting a part of a row.** Nine small coins give two turns, not three, so the division rounds down. Let them run `example-1`.
- **Dividing the total value by 115.** The money may be there in the wrong coins. Let them run `example-3`.
- **Flipping the names.** One turn means Alice took it and Bob is stuck. Let them run `example-2`.

## Prerequisites

- Whole-number division and the remainder after dividing by 2.
- Taking the smaller of two numbers.
