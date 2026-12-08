## Try every block

Write the list out `k` times. Any block is a start and an end on that long list. Try every pair of positions, add up the values between them, and keep the largest sum. The empty block is covered by starting the best at 0.

This is correct, but the long list has up to 10^10 values, so it's O((nk)²) time and far too much memory.

## Run Kadane over every copy

Walk the long list once. Keep the best sum of a block that ends at the current value. That sum is either the value itself or the block that ended before, extended by it. If it drops below zero, restart it at zero, which is the empty block.

This is O(nk) time and O(1) space. Still too slow when `k` is 100,000.

## Two copies, plus the middle in bulk

Look at a block that reaches over three or more copies. If the copy total is zero or less, drop the middle copies: the block gets no smaller, so two copies are enough.

If the total is positive, each middle copy adds exactly that total. So the best such block is the best prefix of the first copy, plus the best suffix of the last copy, plus `k - 2` whole copies. Both the prefix and the suffix may be empty.

So the answer is the larger of two numbers: the best block in two copies, and that formula. Each is one pass over `arr`: O(n) time, O(n) space.

Walk through `[-2, 6, -3]` with `k = 4`. The total is 1. The best prefix is 4 (`-2, 6`), and the best suffix is 3 (`6, -3`). The formula gives 4 + 3 + 2 × 1 = 9. The best block in two copies is only 7, so the answer is 9.

Each middle copy's sum is 1, so the block `6, -3 | -2, 6, -3 | -2, 6, -3 | -2, 6` adds up to 3 + 1 + 1 + 4 = 9.
