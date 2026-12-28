## Pattern

A game where the players' choices don't change the result. Find what is fixed (here, the number of turns), then count by odd and even (a parity argument).

## Key insight

Every turn takes exactly one flower, so a field with `x + y` flowers lasts `x + y` turns. Ana has the odd turns, so she wins exactly when the total is odd. That needs one odd side and one even side.

## Questions that lead there

1. Show `question`. How many flowers can a player take in one turn, and from where?
2. If no flowers are left and it is your move, who took the last one? So did you win or lose?
3. If you know the winner for every smaller field, how do you decide the next one? Show `every-position`, then step through it.
4. Is one good move enough for a win? What must you check before you call a box a loss?
5. Look at the last step. What do the green numbers have in common?
6. Why might that always hold? Show `last-turn` with only the turns. How many turns do five flowers take?
7. Can a player make the game longer or shorter by switching sides? Show the two games.
8. So who takes the last of five flowers? And of four? Show the rest of `last-turn`.
9. When is the sum of two numbers odd?
10. From 1 to 5, how many values are odd, and how many are even? Show `grouped`, one block at a time.
11. How do you get those two counts for any `n`, without a loop?

## Traps

- **Looking for clever play.** Nobody can change who takes the last flower. A common guess is that Ben wins only when the two sides are equal, by copying Ana on the other side. Ask them to try to make Ben win with 2 flowers on one side and 3 on the other, then put the two games of the last-turn picture beside it. Let them run `example-2`.
- **Counting even totals.** It gives the right answer on the first example by chance. Ask who takes the last of three flowers. Let them run `one-by-three`.
- **Losing the extra odd value.** From 1 to an odd number there is one more odd value than even. Halving and rounding down for both drops it. Let them run `example-3`.
- **Counting fields with an empty side.** The boxes in row 0 and column 0 are not pairs to count. Let them run `example-1`.
- **32-bit products.** The largest answer is 5 billion. Ask which type holds it in Java or C++. Let them run `corner`.

## Prerequisites

- Odd and even numbers under addition.
- Dividing whole numbers and rounding down.
- Filling a grid from its smallest case up, for the first approach only.
