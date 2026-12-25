## Pattern

A running maximum: one walk that compares the largest value so far with the value two places ahead.

## Key insight

Every local inversion is also a global one, so only an out-of-order pair two or more places apart can make the counts differ. The largest value two or more places before a value answers for all the values there.

## Questions that lead there

1. Show `question`. Which pairs are out of order here, and which of them are neighbours?
2. How would you answer with no cleverness at all? Show `every-pair`, then step through it.
3. Which cells made both counts grow? Which made only one grow?
4. So what kind of pair must be missing for the counts to match?
5. How many pairs is that for 100,000 values? Can we afford to look at each one?
6. Pick one later value. Of all the values two or more places before it, which single one would you compare it with?
7. If that one is smaller, what do you know about the rest? Show `walk`, then step through it.
8. When we move one place on, how do we get the new largest value without looking back?
9. What if we compared only the two values two places apart? Show `far-pair`, then step through it to the end.

## Traps

- **Looking only at neighbours.** Ask: "Every neighbour pair is out of order by just one. Is any other pair out of order?" Let them run `adjacent-only-trap`.
- **Comparing only values exactly two places apart.** Ask: "Could a value be out of order with one three places away?" Let them run `gap-three-trap`.
- **Comparing with the next value instead of the one two places ahead.** Ask: "Which count does a pair of neighbours add to?" Let them run `pair-swapped`.
- **Comparing before taking in the current value.** Ask: "Which values are at least two places before that one?" Let them run `adjacent-only-trap`.

## Prerequisites

- What a permutation is: each value from 0 to n − 1, once.
- Keeping the largest value so far in one pass.
