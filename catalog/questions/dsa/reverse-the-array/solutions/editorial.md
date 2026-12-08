## Insert each value at the front

Read the values from left to right and put each one at the front of a new list. The last value read ends up first, which is the reverse. The idea is correct, but every insert at the front shifts all the values already placed. With `n` values that adds up to about `n * n / 2` moves: O(n^2) time, O(n) space.

## Copy from the back

Walk the original list from its last position to its first, copying each value into a new list. One pass gives O(n) time. The cost is a second list of the same size, so O(n) space.

## Swap from both ends

Keep one position at the start and one at the end. Swap the two values they point to, then move both one step inward. Stop when they meet. Each value trades places with its mirror image across the middle, so every value moves exactly once, and the middle value of an odd-length list never moves. This works in place: O(n) time and O(1) extra space.

Walk through `[4, 1, 9, 2]`:

| Step | Positions | Values swapped | List now |
|---|---|---|---|
| Start | none | none | 4, 1, 9, 2 |
| 1 | 0 and 3 | 4 and 2 | 2, 1, 9, 4 |
| 2 | 1 and 2 | 1 and 9 | 2, 9, 1, 4 |

After step 2 the two positions have met, so the answer is `[2, 9, 1, 4]`. Two swaps for four values: the work is one step per pair.
