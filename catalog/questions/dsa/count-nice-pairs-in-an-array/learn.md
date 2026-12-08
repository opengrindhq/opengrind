## Pattern

Pairs of positions that must agree on something. Rearrange the condition until each side depends on one position only, then count matches.

## Key insight

The condition can be rewritten so that each position contributes one value on its own side. Positions then form a nice pair exactly when those values are equal, and the pairs can be counted from group sizes.

## Questions that lead there

1. How many position pairs are there in an array of 100,000 values?
2. Write the condition with every term that uses `i` on the left and every term that uses `j` on the right. What does the equation say?
3. Which single value could each position be summarised by?
4. If two positions share that value, how many nice pairs does a group of size `c` give?
5. Why does a sum with the reversal not work the same way?

## Traps

- **Using the sum with the reversal.** Ask what the condition looks like once it is rearranged. Let them run `sum-key-trap`.
- **Forgetting the modulo.** Ask how many pairs a hundred thousand equal values make. Let them run `all-same-large`.
- **Counting ordered pairs.** Ask whether the pair (i, j) and the pair (j, i) are both counted. Let them run `two-equal`.

## Prerequisites

- Hash maps for counting.
- Simple arithmetic on digits.
- Counting pairs from group sizes, and reducing modulo a prime.
