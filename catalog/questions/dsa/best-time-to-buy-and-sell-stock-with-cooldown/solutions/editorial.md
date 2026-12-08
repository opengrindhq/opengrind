## Try every sale day

Work backwards from the last day. For each day `i`, we can skip it, or buy on day `i` and sell on some later day `j`. After the sale, day `j + 1` is cooldown, so the next purchase can happen from day `j + 2`. Keep the best of these choices. The answer is the best value for day 0.

This is correct, and it is short. For each start day there are up to n sale days, so it is O(n²) time and O(n) space. At 5,000 prices that is about 12 million steps. It still fits the limit, but it grows fast, and the next idea removes the second loop.

## Three states per day

On any day you are in one of three situations:

- **holding**: you own a share, and the best profit so far counts its buy price.
- **sold**: you sold today, so tomorrow is a cooldown day.
- **rest**: you own nothing, and you are free to buy tomorrow.

Moving to the next day with price `p`:

- holding: keep holding, or buy from **rest** at `p`.
- sold: sell the share you were holding, at `p`.
- rest: stay at rest, or finish a cooldown from **sold**.

Buying can only come from **rest**, never from **sold**, because a sale yesterday means today is the cooldown. Only yesterday's three values are needed, so the time is O(n) and the space is O(1).

On the first example, `prices = [3, 1, 4, 2, 6]`, the values after each day are (holding, sold, rest):

| Day (price) | Holding | Sold | Rest |
|---|---|---|---|
| 0 (3) | -3 | none | 0 |
| 1 (1) | -1 | -2 | 0 |
| 2 (4) | -1 | 3 | 0 |
| 3 (2) | -1 | 1 | 3 |
| 4 (6) | -1 | 5 | 3 |

The answer is the larger of sold and rest on the last day: max(5, 3) = 5.
