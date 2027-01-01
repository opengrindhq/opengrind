## Check every pair

A queen can attack from across the whole board. So the partners of one queen can be anywhere in the list.

The simplest way is to compare every two queens. Count how many rows apart they are, and how many columns apart. If either number is 0, they share a row or a column. If the two numbers are equal, one slanted line joins them.

The picture below does this on the fourth example. The second grid has a cell for every pair, and each step settles one of them.

<figure data-figure="every-pair"></figure>

No pair is skipped, so the count is right. But 100,000 queens make about 5 billion pairs. That is O(m²) time for `m` queens, and O(1) space. It is too slow. We need to count many pairs at once.

## Count queens on each line

Two queens attack only when they stand on the same line. So stop looking at pairs, and look at lines. If we know how many queens stand on a line, we know how many pairs it holds.

Each queen stands on four lines: a row, a column, a diagonal and an anti-diagonal. The row and the column already have numbers. The slanted lines need a number too.

The picture below finds one for each. Every square on a diagonal has the same `row - column`. Every square on an anti-diagonal has the same `row + column`.

<figure data-figure="line-names"></figure>

Now go through the queens once. Each queen adds one to the counts of its four lines. Keep each group of counts in a hash map, a table that finds a count by its line's number. A number such as -1 works as well as any other.

Watch the counts below. When a queen lands on a line that already has a count, that count grows.

<figure data-figure="tally"></figure>

Last, turn the counts into pairs. On a line of `k` queens, each one pairs with the other `k - 1`. That sees each pair from both ends, so the line holds `k × (k - 1) / 2` pairs. The picture below adds these up, one group at a time.

<figure data-figure="pairs-per-line"></figure>

### Why no pair is missed or counted twice

Two queens that attack share a line, and that line's count includes both. So no pair is missed.

Could one pair be counted on two lines? Two different lines cross in at most one square. Two queens stand on two different squares, so they share at most one line.

Both slanted directions matter. On the test `anti-diagonal-trap`, the queens at (1, 3) and (2, 2) share only an anti-diagonal. Code that forgets that direction returns 0, but the answer is 1.

The total can reach about 5 billion, which doesn't fit in 32 bits. Keep it in a 64-bit integer, and take the remainder by `10^9 + 7` at the end.

### Cost

Each queen changes four counts, and each change takes constant time on average. The counts are then added up once. That is O(m) time for `m` queens, whatever the size of the board. In the worst case every queen starts four new counts, so the space is O(m).
