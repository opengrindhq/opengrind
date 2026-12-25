## Pattern

A two-player game where each move leaves a smaller number. Decide who wins from the small numbers up, then look for a rule: here, odd or even (a parity argument).

## Key insight

From an even number a player can take 1 and leave an odd one. From an odd number every move leaves an even one. The stuck number, 1, is odd, so whoever starts on an even number wins.

## Questions that lead there

1. Show `question`. Which numbers may Alice take from 10, and what does each one leave?
2. Who loses at 1, and why?
3. Who wins at 2? And at 3, where there is only one move?
4. If you know the winner for every smaller number, how do you decide the next one? Show `smaller-first`, then step through it.
5. Is one good move enough to win? What must you check before you call a number a loss? Stop at 9.
6. Look at the last step. What do the green numbers have in common?
7. Will that hold for ever? Show `never-stuck` with only its first row. From an even number, which move always leaves an odd one?
8. Can an odd number have an even divisor? So what can Bob leave? Show the rest of `never-stuck`.
9. Is 1 odd or even? So who faces it in the end?
10. What changes when Alice starts on an odd number?

## Traps

- **Trying to leave an even number.** It feels safe, but it gives the other player the winning side. Ask who wins from 6. Let them run `seven`.
- **Only powers of two win.** The guess fits 2, 4 and 8, then breaks. Let them run `six`.
- **Taking the whole number.** The number taken must be smaller than the board number. If they allow it, 5 looks like a win. Let them run `example-2`.
- **Mixing up whose win it is.** A box is about the player who faces that number. A good move leaves a number that loses. Let them run `example-1`.

## Prerequisites

- Divisors and the remainder operator.
- Odd and even numbers under subtraction.
- Filling a list from its smallest case up.
