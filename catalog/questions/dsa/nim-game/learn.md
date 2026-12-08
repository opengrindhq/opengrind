## Pattern

Work out small cases by hand, find the positions that lose for the player to move, then see which larger piles follow the same rule.

## Key insight

A pile that is a multiple of four is a loss for the player to move. Whatever they take, the other player can take enough to leave a multiple of four again. Every other pile lets the player to move do that, so those piles are wins.

## Questions that lead there

1. Which piles of one, two and three stones are wins for the player to move? Why?
2. What happens on a pile of four, whatever you take from it?
3. From a pile of five, which move leaves a losing pile for your opponent?
4. Once you know four is losing, which piles of eight, twelve and sixteen are losing too?
5. How can you tell from the pile size alone which kind it is?

## Traps

- **Guessing from parity.** Ask what a pile of six does, since it is even and not a loss. Let them run `six-stones-trap`.
- **Using the wrong move size.** Ask what a pile of three does, when a player can take all three. Let them run `three-stones-trap`.

## Prerequisites

- Reasoning about small cases to find a pattern.
- Remainders when dividing by a number.
