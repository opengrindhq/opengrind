## Multiply the others for each position

For each position, multiply every other number. The answer is right, but the work is O(n^2) time, about 10 billion multiplications at 100,000 values. O(1) extra space.

## Prefix and suffix arrays

The answer at a position is the product of everything to its left times the product of everything to its right. Build both sides as two arrays, then multiply them position by position. Each array takes one walk, so the time is O(n), but the two arrays cost O(n) extra space.

## Two passes into the output

The left products can be written straight into the answer. The first pass stores, at each position, the product of everything before it. The second pass walks from the right with one running value, the product of everything after the position, and multiplies it into the answer. O(n) time and no extra array beyond the output.

Division is never needed, and it would fail on a zero.

Take `[2, 3, 4, 5]`. After the first pass the answer is `[1, 2, 6, 24]`. The second pass starts with running 1. At position 3 the answer becomes 24 and the running value becomes 5. At position 2 it becomes 6 times 5, which is 30, and the running value becomes 20. At position 1 it becomes 2 times 20, which is 40, and at position 0 it becomes 1 times 60, which is 60. The result is `[60, 40, 30, 24]`.
