## Pattern

Counting with a hash map: add for one array, subtract for the other, and read the answer from what is left.

## Key insight

For each value, half the difference between its two counts must cross. Each crossing copy costs its own value once, whichever swap carries it, so the choice of partners never changes the total.

## Questions that lead there

1. Show `question`. Which values have too many copies in `a`, and which in `b`?
2. Array `a` has four copies of 8 and `b` has none. One copy crosses. What is the difference now? Show `half-crosses` at its first table.
3. So how many copies of a value have to cross?
4. What if the difference is odd? Show the second table of `half-crosses`.
5. A swap of 8 and 2 costs 10. How much of that is for the 8, and how much for the 2?
6. Show `any-partner`. If the same copies cross with new partners, what happens to the total?
7. Can we always find a partner for every copy? What do the equal lengths tell you?
8. So what do you need to know about each value, and how can one pass over each array collect it?
9. Show `value-by-value`, then step through it. Why does the 3 cost nothing?
10. Could an extra swap ever make the total smaller?

## Traps

- **Paying only the smaller value of a pair.** Ask what one swap costs when it carries a 9 out of a and a 3 out of b. Let them run `pairs-trap`.
- **Counting one side only.** Copies cross from b to a as well, and they cost too. Let them run `example-1`: paying only for the 7 gives 7, not 8.
- **Paying for the whole difference.** Only half the extra copies cross. On `example-1` the mistake gives 16, not 8.
- **Leaving out the odd check.** Halving 1 and rounding down gives 0, so a mismatch looks free. Let them run `example-2`.
- **A 32-bit total.** It overflows when many large values cross. Let them run `full-row`.

## Prerequisites

- Counting items with a hash map.
- Odd and even numbers.
