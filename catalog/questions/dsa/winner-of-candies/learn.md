## Pattern

Simulate a small game, find what each turn really costs, and replace the simulation with a formula.

## Key insight

Every move gives back what just arrived, plus one candy of the player's own. So the first player can make exactly `x` moves and the second exactly `y`. The first player moves first, so they win only when `x > y`.

## Questions that lead there

1. Show `question`. Who gives on move 1, and how many? Who gives on move 2?
2. How would you find the winner with no cleverness at all? Show `every-move`, then step through it.
3. How many moves is that when both piles hold a billion candies?
4. Look at the small grid at the end of `every-move`. What happens to the number each player keeps?
5. On move 5, how many candies has the player just been given? How many more do they need?
6. So what does one turn cost? Show `pot`, then step through it.
7. How many moves can the first player make with `x` candies? And the second player with `y`?
8. What happens when the first player owns more? Show `first-has-more`, then step to the end.
9. What if the piles are equal? Let them answer first, then show `tie`.
10. Now write the answer in one line.

## Traps

- **Giving the tie to the first player.** Ask: "Both have used up their own candies. Whose turn is it?" Let them run `tie-trap`.
- **Letting the gift vanish.** The candies must go to the other player's pile. Let them run `example-3` without that line.
- **Returning the player who is stuck.** The one who can't give is the loser. Let them run `example-2`.
- **Playing out large piles.** The loop is correct, but it needs 2 billion moves on `both-max`.

## Prerequisites

- A loop that keeps a few variables and swaps turns.
- Reading a number pattern off a small worked case.
