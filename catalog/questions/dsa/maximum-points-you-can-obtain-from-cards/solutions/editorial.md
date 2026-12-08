## Try every split of the ends

Taking `a` cards from the left means taking `k - a` from the right, for each `a` from 0 to `k`. Add up the points for each split and keep the largest. This is correct, because every way to take `k` cards is one of these splits.

The cost is the work of each split. Adding the cards one by one takes up to `k` steps per split, and there are `k + 1` splits, so the time is O(k²). The extra space is O(1).

## Cheapest leftover block

The cards you never take are always one block of `n - k` cards in the middle of the row. For any split, the score is the total of all cards minus that block. So the best score is the total minus the cheapest block of length `n - k`.

Find the first block's sum, then move it one card to the right at a time. Each move adds the card that enters and removes the card that leaves, so each step costs constant work. Keep the smallest sum seen.

On the first example, `card_points = [4, 2, 7, 1, 3]` with `k = 3`, the total is 17 and the block length is 2:

| Leftover block | Sum | Cheapest so far |
|---|---|---|
| positions 0–1 (4, 2) | 6 | 6 |
| positions 1–2 (2, 7) | 9 | 6 |
| positions 2–3 (7, 1) | 8 | 6 |
| positions 3–4 (1, 3) | 4 | 4 |

The cheapest block sums to 4, so the best score is 17 − 4 = 13. That is taking the first three cards: 4 + 2 + 7 = 13.

The time is O(n), since the block moves across the row once. The extra space is O(1).
