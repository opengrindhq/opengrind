## Check every pair of days

The lowest price may come after the highest one, so we can't just subtract one from the other.

The sure way is to try every trade. Take each day as the buy, and every later day as the sale. Keep the largest profit, starting from 0 for not trading.

The picture below does this on the first example. The red line is the price paid, and a later column earns the part that rises above it. The grid has a cell for every trade: row is the buy day, column the sell day. Each step fills one row.

<figure data-figure="every-trade"></figure>

No trade is skipped, so it is correct. But 100,000 days make about 5 billion trades. That is O(n²) time and O(1) space, which is too slow.

## Cheapest earlier price for every day

Turn the question around. Fix the day we sell, and ask which earlier day to buy on. The picture below does this for one sale.

<figure data-figure="fixed-sale"></figure>

The sale brings in the same money whatever we paid, so the cheapest earlier day always wins. Each sale needs one number from the past: the lowest price before it.

We can work those numbers out once and store them. `cheapest[i]` is the lowest price on days 0 to `i`. It is the smaller of today's price and the box before, so each box takes one comparison.

In the picture below, the first steps fill that row. The rest sell on each day in turn (green), against the box one day back (blue).

<figure data-figure="cheapest-table"></figure>

Two walks over the days take O(n) time. The extra row takes O(n) space.

## One pass, keeping the lowest price so far

Each box was used once and never again. So we don't need the row, only its newest box. Keep it in one variable, `lowest`, and sell against it as we walk. This is called a running minimum.

The picture below runs it on the first example. The red line is `lowest`. The blue band, from the line up to today's price, is what selling today earns. Brute force filled all fifteen cells of the grid. Here, the crosses leave at most one trade in each column.

<figure data-figure="one-pass"></figure>

### Why nothing is missed

A day leaves the race only when a day at least as cheap is there to replace it. A new low replaces every earlier day, for all later sales. A dearer day never replaces the low we have. So the best buy for each sale is always the one we kept.

`best` must survive a new low. On `[3, 10, 1, 2]` the cheapest day comes after the big rise. Buying there earns 1, but the answer is 7, from the trade already found.

If prices only fall, no trade is worth making. The picture below walks the second example: every trade gets crossed out, and `best` stays 0.

<figure data-figure="only-falls"></figure>

Start `lowest` at the first price. From 0, every sale would seem to earn its full price.

### Cost

Each day takes constant work, so this is O(n) time. Two numbers are kept, so it is O(1) space.

## Largest run of daily changes

There is another way to see the same trade. Holding a share from one day to the next earns that day's change in price. So a trade earns the sum of the changes between its two days.

In the third example, buying at 1 and selling at 8 earns 3 − 1 + 5 = 7, the same as 8 − 1. The best trade is the run of changes with the largest sum.

Walk the changes and keep the sum of the current run. While it is above zero, the buy is still ahead, so a small dip is worth holding through. Below zero, today is a cheaper day to buy, so the run starts again at 0. The picture below shows this on the third example.

<figure data-figure="best-run"></figure>

This is Kadane's algorithm, the standard scan for the largest sum of neighbouring numbers. It also takes O(n) time and O(1) space. A restart here is the same moment `lowest` drops in the pass above.
