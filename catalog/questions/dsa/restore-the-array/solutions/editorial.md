## Try every start for each piece

A string of digits can be cut in a huge number of ways. A long string has far too many lists to write out, so we count them without listing them.

Look at the last number in a list. The picture below takes the fourth example, `210112` with `k = 15`, and groups its three lists by their last number.

<figure data-figure="last-number"></figure>

Take the last number away, and what is left is a list that prints fewer digits. So let `ways[i]` be the number of lists that print the first `i` digits. For each end, try every place the last number could start. If the digits from `start` to `end` make a valid number, add `ways[start]`.

One value has to be set by hand: `ways[0]` is 1. There is one way to print nothing, the empty list.

In the picture below, each step fills one box of the ways row. Every piece stands under the box that counts what comes before it. Watch how few pieces in each row turn blue.

<figure data-figure="every-start"></figure>

This is correct, because every start is tried, and a list has only one last number. So no list is missed or counted twice. But 100,000 digits make about 5 billion pairs of start and end. That is O(n²) time and O(n) space, which is too slow.

## Look back only as far as k has digits

Most of those starts never had a chance. A number with more digits than `k` is always bigger than `k`. So the last number has at most as many digits as `k`, and any start further back can be skipped without reading it.

Here `k = 15` has two digits, so each end needs only two starts. In the picture below, each step reads one piece. Watch the crossed-out empty boxes: those are the starts the first approach looked at for nothing.

<figure data-figure="look-back"></figure>

Building each count from smaller counts already worked out is called dynamic programming.

### Why it's correct

When we fill a box, every box to its left is final. The pieces we skip are all too long, so they would have added 0. The rest are checked for the two rules: no leading zero, and a value of at most `k`.

Both checks are needed. A piece with as many digits as `k` can still be too big. Without the value check, `25` with `k = 10` gives 2 lists, but only [2, 5] fits. And without the zero check, `10` with `k = 10` gives 2, because [1, 0] is counted.

The largest `k`, 1,000,000,000, has ten digits. Stopping at nine digits misses it, and `1000000000` then gives 0 where the answer is 1. In C++ and Java, read the piece into a 64-bit integer: ten digits can be too big for 32 bits.

### Cost

Each end tries at most ten starts, because `k` has at most ten digits. That is O(n) time for `n` digits. The row of counts takes O(n) space. Every sum is reduced modulo 10^9 + 7, so the counts stay small.
