## Walk the sequence

Start with 0 and 1 and keep adding the last two terms. Stop once a term reaches or passes `n`. If that term equals `n`, the answer is true; otherwise it is false. The terms grow fast, so this takes about 20 steps for any `n` up to 10000: O(log n) time, O(1) space.

## Test the formula

`n` is a Fibonacci number exactly when `5 * n * n + 4` or `5 * n * n - 4` is a perfect square. Compute both values, take each one's integer square root, and check whether squaring that root gives the value back. The formula is a known identity, so you can state it and move on. The check is constant work: O(1) time and O(1) space.

## Walkthrough on n = 8

For `n = 8`, the walk adds terms 1, 1, 2, 3, 5, 8. It stops at 8, which equals `n`, so the answer is true.

With the formula, `5 * 8 * 8 + 4` is 324, which is 18 squared, so the answer is true straight away. For `n = 10`, the two values are 504 and 496. Neither is a square, so the answer is false.

The walk is the easier idea to get right under pressure. The formula is the one to reach for once you want a constant-time answer and can explain why the two signs matter.
