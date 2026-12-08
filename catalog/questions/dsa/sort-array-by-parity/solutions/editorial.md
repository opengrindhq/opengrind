## Sort by parity

Give every number a key of 0 for even and 1 for odd, then sort by that key. Evens come first, and numbers with the same key stay in the order they were in.

This is correct and short. It costs O(n log n) time and O(n) extra space, because a general sort does more work than the question asks: it is built to put every item in order, but here only two groups are needed.

## Swap from both ends

Keep a left pointer at the start and a right pointer at the end. Each step looks at the two values under them.

- If the left value is even, it is already in place. Move the left pointer right.
- If the left value is odd and the right value is odd, the right value is in place. Move the right pointer left.
- If the left value is odd and the right value is even, both are in the wrong place. Swap them and move both pointers.

Each step settles at least one value, so one pass is enough: O(n) time and O(1) extra space.

Walkthrough on `nums = [5, 2, 8, 1, 6, 3]`:

| Left | Right | Action | List now |
|---|---|---|---|
| 0 (5, odd) | 5 (3, odd) | right is odd, move right | [5, 2, 8, 1, 6, 3] |
| 0 (5, odd) | 4 (6, even) | swap, move both | [6, 2, 8, 1, 5, 3] |
| 1 (2, even) | 3 (1, odd) | left is even, move left | [6, 2, 8, 1, 5, 3] |
| 2 (8, even) | 3 (1, odd) | left is even, move left | [6, 2, 8, 1, 5, 3] |

The pointers meet at index 3, and the evens 6, 2 and 8 sit before the odds 1, 5 and 3.

With at most 5,000 numbers, either approach is fast enough. In an interview, give the one-pass version.
