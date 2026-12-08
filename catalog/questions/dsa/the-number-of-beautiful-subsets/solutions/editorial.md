## Check every subset

There are at most 2^18 = 262,144 subsets of 18 numbers. For each non-empty one, check every pair and reject it if any pair differs by exactly k. Count the rest.

Each subset costs up to 153 pair checks, so this is O(2^n · n²) time and O(n) space. At 18 numbers that is fast enough, so the brute force is a fair answer here, but the work doubles with every extra number.

## Group by remainder and count along each chain

Two numbers can only clash when they differ by exactly k. So a number can only clash with the numbers `x - k` and `x + k`. Put the numbers into groups by remainder when divided by k. Numbers in different groups never clash. Inside one group, sort the distinct values. Two neighbours in that order clash only when they are exactly k apart, so each group is a line of possible clashes.

Walk one line from the smallest value up. Keep two totals:

- `left_out`: ways to pick from the values so far, with the last value not picked (this includes the empty pick).
- `picked`: ways where the last value is picked.

For a new value with `c` copies, it can be picked in `2^c - 1` ways (any non-empty set of its positions). If it clashes with the previous value, it can only be picked when that one was not: `picked = left_out × (2^c - 1)`. Otherwise it can be added to any earlier pick: `picked = (left_out + picked) × (2^c - 1)`. Then `left_out` becomes `left_out + picked` for the old values.

A line gives `left_out + picked` ways, empty pick included. Multiply the lines, then subtract 1 for the empty group. The time is O(n log n) for the sort, and the space is O(n).

Walk through example 1, `nums = [3, 5, 8]` with k = 2. The remainders are 1 for 3 and 5, and 0 for 8. The line for remainder 1 is 3, 5. For 3: `left_out = 1`, `picked = 1`. Then 5 clashes with 3, so `picked = 1`, and `left_out = 2`. That line gives 2 + 1 = 3 ways. The line for remainder 0 is just 8, which gives 2 ways. The product is 6, minus 1 for the empty group, is 5.
