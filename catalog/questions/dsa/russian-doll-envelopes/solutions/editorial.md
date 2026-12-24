## Best nest ending at each envelope

An envelope must beat the one inside it in two ways at once, wider and taller. And the list comes in no useful order.

So fix the order first. Sort the envelopes by width, narrowest first. An envelope can then only hold ones that come before it.

Every nest has an outermost envelope. So ask, for each envelope: how large is the largest nest with this one outermost? Call it `best[i]`. Look at every earlier envelope that is strictly narrower and strictly shorter, and take the largest `best` among them. This envelope goes around that nest, so `best[i]` is one more. If nothing fits, it is 1.

The picture below runs this on the fourth example. Watch the shaded box: the dots strictly inside it are the envelopes that fit, and their `best` turns green. A dot on the edge is just as wide or just as tall, so it stays out.

<figure data-figure="ending-here"></figure>

The answer is the largest `best`. Nothing is missed, since each envelope gets its turn as the outermost.

This is dynamic programming: each answer is built from earlier ones. Every envelope looks at all those before it, so the time is O(n²). For 100,000 envelopes that is about 5 billion pairs, which is too slow. The space is O(n), for the sorted copy and `best`.

## Sort, then longest rising run of heights

Sorting by width has already dealt with one side. Could we now forget the widths, and only look for heights that rise?

Almost. Two envelopes of equal width can still have rising heights, and they never nest. The picture below sorts equal widths shortest first, on `[[2, 3], [2, 4], [3, 5]]`. Watch the red pair.

<figure data-figure="same-width"></figure>

The fix is in the sort. When widths are equal, put the tallest first. Heights within one width then never rise, so a rising run takes at most one envelope of each width. Now every rising run of heights is a nest, and every nest is a rising run.

What is left is a well-known problem, the longest increasing subsequence of the heights. For each nest size, only the smallest outer height matters, because a shorter outside fits in more envelopes later. Keep those heights in a list, `tails`.

Each new height `h` goes to the first tail that is not smaller than it. The tail before that place is smaller, so this envelope fits around that nest. The new nest is as large as the one it replaces, and no taller. If every tail is smaller, `h` is added at the end, and the largest nest has grown by one.

The tails always rise, so a binary search finds the place. The picture below places each height of the fourth example. Watch the purple tail: each envelope replaces one tail or adds a size.

<figure data-figure="smallest-tails"></figure>

### Why it is right

The list grows only when `h` beats every tail, and then a real nest of that size ends here. So the count is never too big. It is never too small either. Follow any nest from the inside out: each envelope is taller than the one before, so its height lands at least one place further along.

The tails themselves need not be one nest. After 6 × 4 is placed, they come from envelopes that don't fit together. Only their number is the answer.

### The traps

Sorting equal widths shortest first gives 3 on the red pair's example, and the answer is 2.

Searching for the first tail that is bigger than `h` lets equal heights follow each other. On `[[3, 4], [3, 4], [5, 6]]` that gives 3, not 2. Search for the first tail that is not smaller, so an equal height takes the same place.

### The cost

The sort takes O(n log n) time. Each height then does one binary search over at most `n` tails, which adds O(n log n) more. The space is O(n), for the sorted copy and `tails`.
