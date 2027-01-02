## Buy one item at a time

Two kinds of items end up in your hands, and only one kind earns more. The paid ones count toward a bonus. The free ones don't.

The simplest way is to act it out. While the coins cover the price, pay for one item. Keep a second count, `toward`, of the paid items since the last free one. When it reaches `x`, add a free item and set it back to 0.

The picture below uses the last example: 11 coins, 2 coins an item, and one free item for every 3 paid. Watch the rows on the right. A row earns its free item only when its paid places are all full.

<figure data-figure="one-by-one"></figure>

This is correct, because it follows the rule one purchase at a time. But it takes one pass for each paid item. With a billion coins and a price of 1, that is a billion passes. The time is O(z / y) and the space is O(1).

## Pay first, then add the bonus

Look at the finished grids again. We never needed the order of the purchases, only the number of full rows. Counting full rows is a division that drops the remainder.

- Put the coins in rows of `y`. Each full row buys one item, so `paid = z // y`.
- Put the paid items in rows of `x`. Each full row earns one free item, so `free = paid // x`.

The picture below counts both grids this way, one division a step.

<figure data-figure="two-counts"></figure>

The answer is `paid + free`. The loop needed five passes for these coins. Here there are two divisions, however many coins there are.

### Why it's correct

Coins that don't fill a row can't buy an item, so dropping them loses nothing. Paid items that don't fill a row earn nothing either. Free items never join a row of paid items, so no more free items can follow. The second count is the last one.

### The trap: free items that earn more

It is tempting to keep going: take the free items, add the paid ones left over, and divide again. The picture below does that on the same example.

<figure data-figure="free-reused"></figure>

It returns 7, and the answer is 6. That loop solves a different question, where free items count as paid ones. Here the rule says they never do.

Rounding is the other slip. With 34 coins and a price of 7, the division gives about 4.86. That buys 4 items, not 5. In JavaScript, `/` keeps the fraction, so use `Math.floor`.

### Cost

Two divisions and one addition, whatever the input: O(1) time. Three numbers are stored, so the space is O(1). The largest answer is 1,500,000,000, from a billion coins, a price of 1 and a bonus for every 2. That fits in a signed 32-bit integer.
