## Scan for the biggest pile each second

Repeat `k` times: look through all the piles, find one with the most gifts, and replace it with the floor of its square root. At the end, add the piles up.

Each second costs one scan of `n` piles, so the whole run is O(k * n) time, with O(n) space for a copy of the piles. For the limits here this is fast enough to pass, but the work grows with both `n` and `k`.

Walk through `[16, 3, 40]` with `k = 2`. The biggest pile is 40, which becomes 6. The piles are now `[16, 3, 6]`. The biggest is now 16, which becomes 4. The piles are `[4, 3, 6]`, which add up to 13.

## Keep the piles in a max-heap

The only thing you ever need is the biggest pile. A max-heap keeps the biggest value on top. Each second, read the top, replace it with its floor square root, and let the heap move the pile to its new place. A pile that shrinks can become the top again later, and the heap handles that without a separate step.

Building the heap takes O(n). Each second costs O(log n), so the total is O(n + k log n) time, with O(n) space for the heap. The final sum is one pass over the heap.

Walk through the same piles. The heap top is 40, which becomes 6. The top is now 16, which becomes 4. The heap holds 4, 3 and 6, and their sum is 13.
