## Scan the reach

Let `best[i]` be the most you can score when you land on index `i`. You can reach index `i` from any index up to `k` places before it. So `best[i]` is `nums[i]` plus the largest `best` among those earlier indices. Start with `best[0] = nums[0]`. The answer is `best[n - 1]`.

Scanning those `k` entries for every index is correct. It costs O(n·k) time and O(n) space, so it fails when `k` is large.

## Keep the best candidates in a deque

The scan repeats work. Keep a deque of indices whose `best` values decrease from front to back. The front is the best index still in reach. For each new index:

1. Drop the front if it is more than `k` places back.
2. Its score is `nums[i]` plus the `best` value at the front.
3. Pop indices from the back whose score is not above the new one. The new index is closer and scores at least as well, so they can never be needed again.
4. Push the new index.

Each index enters and leaves the deque once, so the whole pass takes O(n) time and O(n) space.

Walk through `[2, -3, 4, -1, -5, 6]` with `k = 2`. The `best` values come out as 2, -1, 6, 5, 1, 11. For index 5, the reach is indices 3 and 4, with scores 5 and 1. So `best[5]` is 6 + 5 = 11. The walk behind it is 0, 2, 3, 5, worth 2 + 4 − 1 + 6 = 11.
