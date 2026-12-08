You run m shops, and each shop has n items. The item in column j of shop i is worth `values[i][j]`. Within a shop, values never increase from left to right, so the rightmost item still on the shelf is always the cheapest one left there.

Days are numbered from 1. On day d you buy exactly one item: pick any shop, and take its rightmost item that has not been bought yet. You pay that item's value times d. Every item must be bought exactly once, and you are free to choose the shop on each day.

Return the largest total you can spend while buying all m * n items.

## Constraints
- `1 <= m <= 10`
- `1 <= n <= 10^4`
- `1 <= values[i][j] <= 10^6`
- Each row of `values` is sorted from largest to smallest.
