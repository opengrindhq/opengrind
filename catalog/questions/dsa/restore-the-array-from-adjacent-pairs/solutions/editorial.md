## Scan the pairs for each step

Every pair tells us who sat beside whom, but not where in the row. And the pairs are shuffled.

A value inside the row has someone on both sides, so it appears in two pairs. A value at an end has nobody on one side, so it appears in one pair. That finds the two ends. The answer starts with the smaller.

From there, follow the pairs. Look for the pair that holds the current value and leads somewhere new. Its other value comes next in the row.

The picture below does this on the last example. Watch how each step goes back to the first pair and starts reading again.

<figure data-figure="scan"></figure>

It is correct, but it reads the same pairs again and again. A row of `n` values needs `n - 1` steps, and each one may read all `n - 1` pairs. Finding the ends this way also reads every pair for every value. That is O(n²) time, about 10 billion reads for 100,000 values. The set of values and the answer take O(n) space.

## Neighbour lists, walk from the smaller end

Every search asks the same question: who sits next to this value? We can write down all the answers in one pass, before the walk starts.

Keep a hash map, a table that finds a value's line in one lookup. Each value's line holds its neighbours. The pair `[4, 8]` puts 8 beside 4, and 4 beside 8.

<figure data-figure="lists"></figure>

The table also shows the two ends: they are the lines with one neighbour. Now start at the smaller end and walk. At each value, one neighbour is where we came from, so the other one must be next. There is never a choice to make.

The picture below walks the same example. The values are joined by a line for each pair. Watch the blue line of the table, the one being read.

<figure data-figure="walk"></figure>

This table is an adjacency list, and the pairs are the edges of a graph shaped like a single line.

### Why it's correct

An end has one neighbour, so the first move is forced. Each value inside the row has two, and one of them is where we came from. So every later move is forced too, until the walk reaches the other end. By then it has passed every value once.

### Don't turn back

The walk has to remember where it came from. The picture below leaves that out and always takes the first neighbour listed. It gets lucky for three moves.

<figure data-figure="turn-back"></figure>

The other slip is to start at whichever end is listed first. On `[[9, 4], [4, 6]]` that gives 9, 4, 6. The answer is 6, 4, 9, because 6 is the smaller end.

### Cost

Building the table reads each pair once. Finding the ends reads each line once. The walk makes `n - 1` moves, and each looks at two neighbours at most. That is O(n) time.

The table holds two entries for each pair, so it takes O(n) space.
