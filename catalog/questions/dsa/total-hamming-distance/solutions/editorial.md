## Compare every pair

Take each pair of positions `i < j`, XOR the two numbers, and count the 1 bits in the result. That count is their Hamming distance. Add it to a running total.

This is correct and simple. But with 10,000 numbers there are about 50 million pairs, so it is O(n²) time. It is too slow for the largest tests.

## Count the ones in each column

Look at one bit column at a time. Two numbers differ in that column when one has a 1 there and the other has a 0. If `ones` numbers have a 1 in the column and `n - ones` have a 0, then exactly `ones × (n - ones)` pairs differ there.

Each pair's distance is the sum of its column differences, so the total over all pairs is the sum of these products over all columns. Numbers up to 10^9 need 30 columns. The work is one pass per column: O(n) time with a fixed factor of 30, and O(1) extra space.

Walk through the first example, `nums = [7, 1, 12]`:

| Column | Bits (7, 1, 12) | Ones | Zeros | Pairs that differ |
|---|---|---|---|---|
| 0 | 1, 1, 0 | 2 | 1 | 2 |
| 1 | 1, 0, 0 | 1 | 2 | 2 |
| 2 | 1, 0, 1 | 2 | 1 | 2 |
| 3 | 0, 0, 1 | 1 | 2 | 2 |

Columns 4 and up are all zeros, so they add nothing. The total is 2 + 2 + 2 + 2 = 8, which matches the pair-by-pair count.
