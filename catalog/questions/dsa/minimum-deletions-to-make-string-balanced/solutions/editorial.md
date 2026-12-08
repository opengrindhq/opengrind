## Try every split point

A balanced string has all its remaining a's before all its remaining b's. So choose a split point. Everything left of it must be a's, so delete the b's there. Everything right of it must be b's, so delete the a's there. Try every split point and keep the smallest total.

This is correct, but each split recounts both sides. With 100,000 characters that is about ten billion character checks. The work is O(n²) time.

## Count with two arrays

Build two arrays once. One holds the number of b's before each split. The other holds the number of a's after each split. The cost of a split is then one lookup from each array, and the answer is the smallest cost over all splits.

Building each array takes one pass, so the work is O(n) time and O(n) space.

## Scan once, keeping the b count and the best cost

The arrays hide a simpler fact. Walk the string from left to right. Keep `b_seen`, the number of b's so far, and `deletions`, the fewest deletions for the prefix read so far.

- A b adds to `b_seen`. It costs nothing yet, because it may still be kept.
- An a has two choices. Delete it, which costs one more than before. Or keep it, which means every b before it must go, costing `b_seen`. Take the smaller.

On `bbaba`:

| Character | b seen | Deletions |
|---|---|---|
| b | 1 | 0 |
| b | 2 | 0 |
| a | 2 | min(0 + 1, 2) = 1 |
| b | 3 | 1 |
| a | 3 | min(1 + 1, 3) = 2 |

The answer is 2. Deleting the two a's leaves `bbb`.

This reads the string once: O(n) time and O(1) extra space.
