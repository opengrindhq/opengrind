## Check every pair on each find

One `find` on a few numbers is easy. What's hard is that the numbers stay and the finds keep coming. Each one asks for a different value, so an old answer doesn't help.

The simplest way is to keep the numbers in a list. `add` appends one. `find` adds every pair of entries and returns true when a sum hits the value.

The picture below runs two finds on the fourth example. Each find has its own grid, with a cell for every pair.

<figure data-figure="every-pair"></figure>

It is correct, because no pair is skipped. The second loop starts after the first position, so no entry is ever added to itself.

But the second find works out sums the first one already had. With 9,000 numbers stored, a find that returns false adds about 40 million pairs. An `add` takes O(1) time, a `find` takes O(n²), and the list takes O(n) space.

## Count each number and look up each partner

Take one stored number, 4, and the value 7. Only 3 can complete that pair. So we don't have to add 4 to everything else. We only have to ask whether 3 is stored.

A hash map answers that in one lookup, however many numbers it holds. It is a table that finds an entry by its key. Here the key is the number, and beside it we keep how many copies were added.

`find` goes through the different numbers in the table. For each `x`, it looks up `value - x`. In the picture below, watch the grids: one lookup settles all that is left of a row.

<figure data-figure="ask-partner"></figure>

The same two finds took ten sums before, and take six lookups now. The gap grows with the numbers stored: 9,000 lookups at most, in place of 40 million sums.

### A number that is its own partner

In the last grid, 4 needs another 4. Finding 4 in the table proves nothing, because that is the entry we started from. A pair needs two entries, so the count must be at least 2.

The picture below shows the second example, where the same find is asked before and after a second copy arrives.

<figure data-figure="second-copy"></figure>

Two near-misses keep only which numbers are stored, without counts. One accepts any partner it finds, so it returns true for a single 5 and the value 10. The test `edge-self-not-pair` catches it. The other never lets a number pair with itself, so it misses two zeros that make 0. The test `edge-zero-pair` catches that one.

### Why nothing is missed

Suppose two entries make the value. If their numbers differ, the walk reaches one of them, and its lookup finds the other. If their numbers are equal, the walk reaches that number and sees a count of 2 or more. And `find` returns true only in those two cases, so it never invents a pair.

### Cost

An `add` changes one count, so it takes O(1) time on average. A `find` makes at most one lookup for each different number, so it takes O(n) time for n stored numbers. The table takes O(n) space. Copies of a number share one entry, so repeats cost nothing extra.

`value` can be near the edge of a 32-bit integer, and `x` can be negative. So C++ and Java work out `value - x` in a 64-bit integer.
