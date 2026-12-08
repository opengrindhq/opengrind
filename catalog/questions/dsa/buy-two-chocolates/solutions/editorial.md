## Try every pair

Take each pair of different chocolates, add their prices, and keep the lowest total that the money can cover. If any pair fits, the answer is your money minus that lowest total. If none fits, the answer is your full money.

This checks about n²/2 pairs. With at most 50 prices that is about 1,200 pairs, so it is quick here. It takes O(n²) time and O(1) extra space.

## Keep the two smallest prices

The cheapest pair is always the two smallest prices in the list. So there is no need to compare pairs. Scan the list once and hold two values: the smallest price seen so far, and the second smallest.

When a new price comes in:

- If it is below the smallest, it becomes the new smallest, and the old smallest moves into second place.
- Otherwise, if it is below the second smallest, it takes second place.

On `prices = [4, 9, 6, 2]` with `money = 10`:

| Price read | Smallest | Second |
|---|---|---|
| 4 | 4 | (none) |
| 9 | 4 | 9 |
| 6 | 4 | 6 |
| 2 | 2 | 4 |

The two smallest are 2 and 4, costing 6. That leaves 10 - 6 = 4.

This takes O(n) time, one pass, and O(1) extra space.
