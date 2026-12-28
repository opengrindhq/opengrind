## Count and sort every window

One window is easy: count its values, rank them, and add up the top `x`. The hard part is how many there are: 100,000 numbers can make 50,000 windows of 50,000 numbers each.

Start with the plain way. For each window, count from scratch. Sort the values by copies, then by value, highest first. Then add copies × value for the first `x`.

The picture below walks the first example. In the first window, 8, 3 and 2 all appear once. The biggest of them, 8, takes the second place.

<figure data-figure="sort-each-window"></figure>

This is correct, because it does what the question says. Each window costs O(k log k) time, so all of them cost O(n × k log k). The counts take O(k) space. For long windows that is far too slow, and most of it is repeated work.

## Keep live (count, value) pairs in a ranked tree

When the window slides, one number leaves and one comes in. So at most two values change their count, each by one. Every other value keeps its place in the ranking.

Write each value in the window as a pair: its copies and its value. Call a pair **live** while it is true of the current window. A slide only moves two live pairs.

### Give every pair a fixed place

Slide the window once, just to collect every pair that ever comes up, and sort them. Each number that comes in makes at most one new pair. A number that leaves takes its value back to a count it had on the way up. So there are at most `n` pairs, and each gets a fixed place, lowest first.

Then slide again and watch which places are live. The sum of all live pairs is easy to keep. Subtract the lowest ones, those beyond the top `x`, and the answer is left.

<figure data-figure="live-pairs"></figure>

### Add up the lowest pairs quickly

Walking along the places to find the lowest live pairs could take `n` steps for each window. So keep totals for blocks of places. Each block stores how many of its pairs are live, and what they are worth.

In the picture below, place 5 is the pair 2 × 3. When it goes live, only two blocks change.

<figure data-figure="blocks"></figure>

Block sizes are powers of two, so a place is in at most about 17 blocks, even with 100,000 places. This layout is called a Fenwick tree, or binary indexed tree.

To add up the lowest pairs, try the biggest block first. If it holds no more live pairs than we still need, take it whole and go on from where it ends. If it holds too many, skip it. Either way, halve the size and try again. If a window has no more than `x` live pairs, there is nothing to leave out, so its sum is the whole total.

<figure data-figure="walk-down"></figure>

### Why nothing is missed

A block is taken only when all its live pairs belong to the lowest ones we need. A skipped block holds too many, so the last pair we need is inside it, and the smaller blocks search there. If nothing is needed any more, no block with a live pair is taken.

The order of the pairs must match the question's ranking. Copies come first, then the value. On `nums = [8, 3, 8, 3, 1]` with `k = 4` and `x = 1`, both 8 and 3 appear twice in the first window. Ranking the smaller value higher gives 6, but the answer is 16.

A count change is two moves: take the old pair out, then put the new one in. Leave the old one live and the value is counted twice.

### Cost

Sorting the pairs takes O(n log n) time. Each slide makes at most four block updates and one walk, each O(log n). So the whole run is O(n log n) time. The pairs, their places and the blocks take O(n) space.

A sum can reach 100,000 × 1,000,000,000, so it needs a 64-bit integer.
