## Check every subset

A group can hold any mix of numbers, and one bad pair spoils it. The hard part is counting the good groups without looking at each one.

First, look at each one. For every non-empty group, compare every two of its values. Count the group if no pair differs by exactly `k`.

The picture below does this for `nums = [3, 5, 8]` with `k = 2`. Each column is one group.

<figure data-figure="every-group"></figure>

Nothing is missed, because every group gets a column. But each extra number doubles the columns. With 18 numbers there are 262,143 groups, and one group can hold 153 pairs. That is O(2^n · n²) time and O(n) space. It passes at this size, but 40 numbers would be hopeless.

## Group by remainder and count along each chain

A number `x` can clash only with `x - k` and `x + k`. Most numbers have nothing to do with each other, so checking them together is wasted work.

Adding `k` never changes the remainder when you divide by `k`. So give each remainder its own line, with its values in order. Numbers in different lines never clash. In one line, a value can clash only with the value right before or after it.

The picture below places `nums = [4, 2, 5, 8, 2]` with `k = 2`. Watch the space between 4 and 8.

<figure data-figure="lines"></figure>

### Count one line

Go along a line from its smallest value. At each value, split the allowed groups so far into two counts:

- `left_out`: groups without the last value. The empty group is one of them.
- `picked`: groups with the last value.

Now take the next value. Leaving it out keeps every group, so the new `left_out` is the old `left_out + picked`.

Picking it depends on the value before. If the two clash, only the `left_out` groups can take it. If not, all of them can. A value with `c` copies can be picked in `2^c - 1` ways, one for each non-empty choice of its positions. So multiply by that.

In the picture below, each step fills one row from the row above.

<figure data-figure="walk"></figure>

Carrying a few totals from one item to the next like this is called dynamic programming.

### Put the lines together

Lines never clash with each other. So any pick from one line goes with any pick from another, and the totals multiply. At the end, subtract 1 for the group that picks nothing.

<figure data-figure="multiply"></figure>

### Why it's correct

Every allowed group either has the last value or doesn't, so it lands in exactly one of the two counts. The next value only needs to know which one, because nothing earlier in the line can clash with it.

Two near-misses break this. Sharing a remainder is not enough to clash: with `nums = [1, 5]` and `k = 2`, all 3 groups are allowed, but blocking 5 after 1 gives 2. Copies matter too: `nums = [2, 2, 5]` with `k = 1` has 7 groups, but counting the value 2 once gives 3.

### Cost

Sorting the distinct values takes O(n log n) time. The walk visits each of them once, with constant work. The counts and the lines hold at most `n` values, so the space is O(n).
