## Try every value in every row

Taking the largest value in each row sounds right, but two rows may want the same value. Only one of them can have it, and the other falls back to something smaller. We can't tell from one row alone which should give way.

The simplest way is to try everything. The top row takes one of its values, then the next row takes one that is still free, and so on. After the last row, compare the sum with the best so far.

A row gives nothing only when all its values are taken. Skipping a row that has a free value never helps. If a later row wanted that value, this row can take it instead, for the same sum.

The picture below runs this on a grid of two rows. The first path takes the largest value it can in each row, and it doesn't win. Watch the two orange boxes too.

<figure data-figure="every-choice"></figure>

It is correct, because every choice is tried. But the choices multiply with every row: ten rows of ten values can make 10 billion. For `R` rows and `C` columns, that is O(Cᴿ) time. The lists of values take O(R · C) space.

## Take the values one at a time

Under both orange boxes, the bottom row has the same choices. So the smaller sum can never catch up, and we could drop it.

To use this everywhere, we must know when two choices leave the same things for later. Going row by row, that depends on which values are taken, and 100 different values have far too many combinations.

There are only ten rows, so turn the question round. Take the different values one at a time, from smallest to largest. Give each value to one row that holds it, or to nobody.

<figure data-figure="same-future"></figure>

Once a value has been offered, it never comes back. So it no longer matters which values were taken, only which rows are used. **For each group of used rows, one number is enough: the best sum so far.** Ten rows make only 1,024 groups.

When a value comes up, look at each row that holds it. Take every group without that row and add the value. The result belongs to the group with that row included, and it stays only if it beats the sum already there.

In the picture below, watch the box for both rows at the end. The 9 is offered to the top row first, then to the bottom row.

<figure data-figure="one-value-at-a-time"></figure>

Giving the 9 to the top row makes 12. Giving it to the bottom row makes 13, because the top row can keep its 4.

### Storing a group as a number

Give each row one bit, which is 1 once the row is used. A whole group then fits in one integer, called a bitmask. Rows 0 and 2 make binary `101`, which is 5. Using row `r` turns on bit `r`. This is dynamic programming over subsets, or bitmask DP.

### Why the old sums are copied first

A value may be in several rows, but only one of them can use it. So every addition must start from a sum made before this value came up. That is the upper line in the picture.

The picture below keeps one line instead, on the test `limit-values`.

<figure data-figure="no-copy"></figure>

It returns 200, and the answer is 199.

### Why nothing is missed

In the best choice, each value goes to one row or to nobody. Read value by value, that is one path through the groups. At each group on it, we keep the best sum, and a better sum there only makes the end better.

The answer is the largest number in any box, not always the box for all the rows. In `example-2`, no choice can use both rows.

### Cost

The grid has at most `R · C` pairs of a row and a value in it. Each pair goes through all `2ᴿ` groups once, so the time is O(R · C · 2ᴿ). For a ten by ten grid that is about 100,000 steps. The table and its copy take O(2ᴿ) space, and the lists of rows for each value take O(R · C).
