## Pattern

Dynamic programming over pairs of GCD values: take the numbers one at a time, and keep one count for each pair of GCDs. Then a faster count that adds and removes overlapping groups, called inclusion-exclusion.

## Key insight

Later numbers change a side only through its GCD. So all splits with the same two GCDs can share one count.

For the faster way: splits whose values share a divisor are easy to count, because each position chooses on its own. Exact GCDs come back by adding and taking away those counts.

## Questions that lead there

1. Show `question`. What can happen to one position?
2. How many splits is that for 2 numbers, and for 200? Show `every-split`, then step through it.
3. Why doesn't the split with two empty sides count?
4. The first side has GCD 6, and a 4 joins it. What do you need to know about the numbers already there?
5. So which splits can share one count?
6. What is the GCD of an empty side after `x` joins it?
7. Show `gcd-table`, then step through it. Before each step, ask which two cells will grow.
8. After the last number, which cells make the answer?
9. Forget exact GCDs for a moment. The first side takes only multiples of 1, the second only multiples of 2. How many choices does each number in `[2, 2, 1]` have? Show `choices` one stage at a time.
10. Which cells of the table does that count cover?
11. We want only the top left cell. Which blocks would you add, and which would you take away? Show `blocks`, then step through it.
12. Why is the bottom right cell added back?
13. What sign should the block for 6 get, and why is the one for 4 skipped?

## Traps

- **Updating the table in place.** Ask whether one number could land on both sides. Let them run `lone-200`.
- **Counting two empty sides.** Ask what the two GCDs are before any number is placed. Let them run `example-1`.
- **Two choices for a multiple of both.** Ask for every place such a number can go. Let them run `example-3`.
- **Leaving the overlap in.** Ask whether two sides that share 1 must have GCD 1. Let them run `example-4`.
- **No modulo.** Ask how big the count can get for 200 positions. Let them run `all-ones-200`.

## Prerequisites

- The GCD of two numbers, and why it only falls or stays as more numbers join.
- A 2D table filled from an older copy of itself.
- For the faster way: prime numbers, multiples, and the least common multiple.
