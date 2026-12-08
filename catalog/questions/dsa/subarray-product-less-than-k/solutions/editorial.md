## Try every start

Take each position as the start of a run. Multiply the values one at a time, moving right. Once the product reaches `k`, stop, because every longer run from this start has a product of at least `k` too. Count the runs that stayed below `k`.

This is correct, and it stops early when values are large. In the worst case it checks about n²/2 runs, so it is O(n²) time and O(1) space. When every value is 1 and `k` is large, no run stops early, and this takes too long at the largest size.

## Sliding window

Keep a window from a left edge to a right edge, along with the product of its values. Move the right edge one step to the right and multiply in its value. While the product is at least `k`, divide out the value at the left edge and move the left edge right.

Every value is at least 1, so the product never shrinks as the window grows. Once the window is too big, moving the left edge is the only way back under `k`, and the left edge never has to move back. Each value enters and leaves the window once, so the work is O(n) time and O(1) space.

For each right edge, every start inside the window gives a valid run, and there are `right - left + 1` of them. Add that width to the count.

Take `nums = [2, 3, 4]` with `k = 10`. At the first value, the window is `[2]`, with product 2, and adds 1. At the second, the window is `[2, 3]`, with product 6, and adds 2. At the third, the product is 24, so the left value 2 goes, giving 12, then the left value 3 goes, giving 4. The window is `[4]` and adds 1. The total is 4.

If `k` is 1 or less, no run qualifies, because every product is at least 1. The code returns 0 at once.
