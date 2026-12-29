## Compare every far-enough pair

Two things must hold at once. The positions must be far apart, and the values must be close. Sorting the list brings close values together, but it loses the positions.

The simplest way needs no sorting. For each position `i`, the first partner far enough after it is `i + x`. Compare `i` with that one and every one after it, and keep the smallest difference. When `x` is 0, start at `i + 1`, because a position never pairs with itself.

The picture below runs this. A blank cell is a pair to check, and each step fills one row.

<figure data-figure="every-pair"></figure>

It is correct, because no allowed pair is skipped. But 100,000 numbers with a small `x` make about 5 billion pairs. That is O(n²) time and O(1) space, which is too slow.

## Sorted values of the far-enough positions

Take one position, and look only at the positions far enough before it. Put their values on a number line. Going left from our number, the first value we meet beats all those behind it. The same holds going right.

<figure data-figure="two-sides"></figure>

So each position needs two lookups, not a whole row of comparisons. For that, the far-enough values must be kept in sorted order.

Which values are far enough? Walk `i` from left to right. Each time `i` moves on by one, exactly one more position becomes far enough: `i - x`. It stays far enough for every later `i`. So we let its value in once and never take it out.

The picture below runs this. Watch 5's turn: 4 is only 1 away in value, but it sits right beside 5, so it isn't in yet.

<figure data-figure="sweep"></figure>

C++ and Java have a sorted structure built in: `multiset` and `TreeMap`. Each finds the nearest value on either side in O(log n) steps.

### In Python and JavaScript: counting blocks

These two have no such structure, so the code builds the lookup from counts. All the numbers are known from the start, so sort the different values once. Each value then has a fixed place.

Now keep a count for each block of places. One count for each place would be slow to add up. Blocks of 1, 2, 4 and more places overlap just enough to make both jobs short. This is a Fenwick tree, also called a binary indexed tree.

<figure data-figure="blocks"></figure>

Suppose `c` of the values let in are at most our number. The nearest one below, or equal, is number `c` from the left. The nearest one above is number `c + 1`. If `c` is 0, nothing is below. If `c` is all of them, nothing is above.

To find a value by its number, jump over blocks, biggest first. The picture below makes three such searches on the second example.

<figure data-figure="find-by-number"></figure>

### Why nothing is missed

Every allowed pair has a later position. When its turn comes, the earlier one is already in. The best partner is the nearest value below or above, and we check both. Checking only below fails on the last example: it returns 3, because 18 never meets the 20 above it.

Letting values in too early fails there too. If each position went in right after its own turn, 4 and 5 would meet, and the answer would be 1.

### Cost

Sorting the values takes O(n log n) time. Then each position does one insert and two lookups, each O(log n). The total is O(n log n) time. The stored values take O(n) space.
