## Try every pair of counts

There are two numbers to choose, and each one limits the other. The more pens you buy, the fewer pencils you can still pay for.

The simplest way is to try every pair. Start with no pens and add pencils one at a time until the price goes over `total`. Then do the same with one pen, two pens, and so on.

The picture below runs this on the first example. Each cell of the grid is one pair of counts. Watch the count go up by one at every step.

<figure data-figure="every-pair"></figure>

It is correct, because each pair is a different cell and no cell that fits is skipped. But it takes one step for each pair it counts. With a `total` of a million and both prices 1, that is about 500 billion steps. The time is O((total / cost1 + 1) × (total / cost2 + 1)), and the space is O(1).

## Loop over the pricier item and fill with the cheaper one

Look at one row of that grid. The pairs that fit start at 0 pencils and run to the right without a gap. So we don't need to walk along the row. We only need to know where it ends.

Suppose the number of pens is fixed. They are paid for first, and `left` is the money that remains. It buys at most `left // cost2` pencils, rounded down, because part of a pencil is no use. Every smaller number fits too. So does 0, which adds one more:

`choices = left // cost2 + 1`

In the picture below, the bar is the money. Watch the orange part grow and the row of pairs get shorter.

<figure data-figure="whole-row"></figure>

Eleven steps have become four, one for each row.

### Which item gets the rows

Either item can be the one we fix, and the count is the same. Only the number of steps changes. The pricier item has fewer counts that fit, so it gives fewer rows. In the first example that was the pen. In the fourth example, it is the pencil.

<figure data-figure="fewer-rows"></figure>

The gap can be huge. If a pen costs a million, a pencil costs 1 and `total` is a million, there are two rows for pens. There would be 1,000,001 for pencils.

### Why nothing is missed

Every pair has exactly one count of the pricier item, so it lies in exactly one row. Each row counts all its pairs once. The loop visits every row whose first pair, with none of the cheaper item, fits. If that pair costs too much, so does the rest of the row, and so do all later rows.

The end of the loop is where a near miss happens. Spending exactly `total` is allowed, so the test is `spent <= total`. The picture below uses `<` instead.

<figure data-figure="spend-all"></figure>

The test `exact-budget-trap` catches this too. A pen costs all the money there, and the strict loop returns 3 instead of 4.

### Cost

There is one step for each count of the pricier item, and each step is one division. That is O(total / max(cost1, cost2)) time, at most about a million steps. A few numbers are stored, so the space is O(1).

The count itself can pass 500 billion. In C++ and Java it needs a 64-bit integer.
