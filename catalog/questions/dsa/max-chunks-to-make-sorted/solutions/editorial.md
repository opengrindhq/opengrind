## Try every set of cuts

A cut can go after any position, or not. There are 2^(n-1) ways to choose the cuts. For each choice, cut the list into pieces, sort each piece, join them, and check whether the result is the sorted list. Keep the choice with the most pieces.

This is correct. With at most 10 values there are at most 512 choices, so it is quick at this size. Its time is O(2^n · n log n), which only becomes a problem with many more values. The space is O(n).

## Count the positions where the running maximum matches

Walk from the left and keep the largest value seen so far. After position `i`, the first `i + 1` values hold exactly the numbers 0 to `i` when that largest value is `i`. The values are all different and all between 0 and n - 1, so a left part whose largest value is `i` can hold nothing else. A cut there is safe, so count it.

On `[0, 2, 1, 3]`:

- Position 0: the largest value is 0, which equals 0. Cut. Count 1.
- Position 1: the largest value is 2, which is not 1. No cut.
- Position 2: the largest value is 2, which equals 2. Cut. Count 2.
- Position 3: the largest value is 3, which equals 3. Cut. Count 3.

The answer is 3, the pieces being `[0]`, `[2, 1]` and `[3]`.

One pass with a single running value: O(n) time, O(1) space.
