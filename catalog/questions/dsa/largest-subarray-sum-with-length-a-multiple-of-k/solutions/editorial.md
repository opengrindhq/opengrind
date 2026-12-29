## Try every start and every valid length

The values can be negative, so a longer piece is not always better. And only some lengths are allowed.

The simplest way is to try every allowed piece. To get each sum fast, first keep a running total from the front of the list. Call position 0 the place before the first value, and position `p` the place after `p` values. In `[4, -2, -6, 5, 1]` the totals at positions 0 to 5 are 0, 4, 2, -4, 1, 2.

The sum of a piece is the total at its end minus the total at its start. This is called a prefix sum.

So fix a start, then step the end by `k` at a time. The picture below runs this on the first example, with `k = 2`. The grid has a cell for every piece: the row is its start, the column its end.

<figure data-figure="every-piece"></figure>

It is correct, because no allowed piece is skipped. But with 200,000 values and `k = 1` there are about 20 billion pieces. That is O(n² / k) time, and O(n) space for the running totals.

## Keep the lowest running total for each leftover

Fix one end. Its total is the same for every piece that ends there. So the best start is the allowed one with the lowest total.

Which starts are allowed? The length is the end position minus the start position. Divide each position by `k` and look at what is left over. The length is a multiple of `k` exactly when both positions have the same leftover. With `k = 2`, position 5 pairs with positions 1 and 3, which all leave 1.

So for each leftover, one number is enough: the lowest running total seen so far at a position with that leftover. At each position:

1. Work out its leftover, `position % k`.
2. If a total is kept for that leftover, subtract it from the running total. Keep the largest result.
3. Keep the running total for that leftover, if it is the first one or lower than the one kept.

The picture below runs this on the same list. Each end fills at most one cell of its column, the best one. Watch position 3: its total, -4, replaces the 4 from position 1. That start is never needed again, so its last piece is crossed out.

<figure data-figure="lowest-start"></figure>

### Why nothing is missed

Take two starts with the same leftover. Every later end that can use one can use the other. The end's total is the same for both, so the lower start total always gives the larger sum. The higher one can be forgotten.

Leftover 0 starts with a total of 0, for position 0. Without it, pieces that begin at the front would be missed. On `[2, -1, 4]` with `k = 3`, the whole list is the only allowed piece.

### Why one lowest total is not enough

It is tempting to keep a single lowest total for all positions. The picture below does that on `nums = [4, 5, 3]` with `k = 2`.

<figure data-figure="one-lowest"></figure>

It returns 12, from a piece of three values. The answer is 9.

### Two slips in the code

Subtract before you update. If the current total is stored first, it can be subtracted from itself, which is an empty piece with sum 0. On `[-3, -4]` with `k = 2` the answer is -7, and that slip returns 0. Starting the best sum at 0 goes wrong in the same way.

The sums also need 64 bits. Three values of minus a billion already pass what 32 bits can hold.

### Cost

Each position takes constant work, so this is O(n) time. One total is kept for each leftover, and there are `k` of them, so it is O(k) space.
