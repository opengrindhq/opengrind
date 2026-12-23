## Pattern

Bitmask dynamic programming: one best score for each set of removed numbers.

## Key insight

Games that removed the same numbers have the same choices left, on the same turn. So only the best score for each set matters.

## Questions that lead there

1. Show `question`. If 8 and 9 go on turn 1, what do they score? What would they score on turn 2?
2. Would you take the pair with the biggest gcd first? What does that total for these four numbers?
3. How could you be sure to find the best game, with no cleverness at all? Show `every-order`, then step through it.
4. Suppose the list were longer, and those four numbers were gone after two turns. In how many orders could that have happened?
5. Which turn comes next in each of those games, and which numbers can it take?
6. So which of their scores is worth keeping?
7. What would you store, then, and for which sets? Show `removed-sets`, then step through it.
8. How can one integer say which of the 14 numbers are gone?
9. In what order can you go through those integers, so that a set's score is final before you play on from it?

## Traps

- **Largest gcd first.** Ask: "Which turn would you like your biggest gcd to land on?" Let them run `biggest-gcd-first`.
- **Turn counted from zero.** Ask: "What is the first pair multiplied by?" Let them run `two-equal-pairs`.
- **Sorting and pairing neighbours.** Ask: "Must two close numbers share a large gcd?" Let them run `biggest-gcd-first`, where 2 and 3 become neighbours.
- **Taking the turn from the loop position.** Ask how many numbers are gone at this set. Let them run `powers-of-two`, which has three turns.

## Prerequisites

- The greatest common divisor, and a way to compute it.
- Setting and testing one bit of an integer.
- Filling a table from smaller cases to larger ones.
