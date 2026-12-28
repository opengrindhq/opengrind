## Sort each part

One median is easy: sort the part and read its middle. The hard part is doing it 100,000 times, for parts that may each cover most of the array.

The picture below answers three queries on the fourth example this way.

<figure data-figure="sort-again"></figure>

It is correct, because sorting puts the median at a known place. But a part can hold 100,000 values, and every query sorts from scratch. That is O(Q · N log N) time and O(N) space, far too slow. The parts overlap, so we want to do some work once and use it for every query.

## Persistent segment tree over value ranks

We don't need the part in order. We need one value: the one at place `k = (length + 1) // 2`, counting from the smallest.

So ask a smaller question. How many of the part's values lie in the lower half of all the values? If there are at least `k`, the median is in the lower half. If not, it is in the upper half. Either way, half of the values are ruled out. Ask again on what is left until one value remains.

### Count for any part

Each question needs a count for the part, without reading the part. Prefixes give us that. A prefix is the first few values of the array.

Keep one row of counts for each prefix, with a count for every range the halving can ask about. The picture below fills the rows. Watch how few boxes are new.

<figure data-figure="prefix-counts"></figure>

Now take one row from another. The first 6 values hold three from the range 10 to 20, and the first value alone holds one. So positions 2 to 6 hold 3 − 1 = 2. Two boxes give the count, however long the part is.

### Share the boxes that don't change

Full rows would take too much memory: 100,000 rows of about 200,000 counts. But a new value changes only the ranges that hold it.

So draw each row as a tree, where a range links to its two halves. This is a segment tree. To add a value, make new boxes for the ranges that hold it and link to the old boxes for the rest.

<figure data-figure="share"></figure>

No old box is ever changed, so every earlier row can still be read from its own top box. A tree that keeps its old versions like this is called persistent.

### Walk down two rows at once

For a query, start at the top of two rows: the one at the end of the part, and the one just before its start. Subtract their counts for the lower half, then move both the same way.

Going to the upper half skips `in_left` smaller values, so take that many off `k`.

<figure data-figure="walk"></figure>

### Why it's correct

Every value in the part lies in one of the two halves, and everything in the lower half comes first in sorted order. So the count decides which half holds place `k`. The half we drop can't hold it. With `k` lowered after an upper turn, the same is true at the next step.

Two slips are common. One is forgetting to lower `k`. For positions 2 to 4 of `[-7, 4, -2, 9, -5]`, that gives 9 instead of 4. The other is taking off the row at the part's first position, not the one before it, which leaves that first value out. For all of `[1, 2, 3, 4, 5, 6, 7]`, that gives 5 instead of 4.

### Cost

The code works on ranks: each different value's place in sorted order. With 100,000 different values, halving reaches a single one in 17 steps. So each value adds at most 18 boxes, and each query takes at most 17 counts.

In all, that is O((N + Q) log N) time, sorting included. The boxes take O(N log N) space.
