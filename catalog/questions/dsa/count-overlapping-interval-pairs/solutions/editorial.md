## Check every pair

Each interval can overlap many others, in many ways: crossing, sitting inside, or touching at one point. We need one test that covers them all.

Take two intervals. Look at the later of their two starts and the earlier of their two ends. If the later start is at or before the earlier end, both intervals hold every point between those two. If it is after, one interval stopped before the other began.

So `max(start[i], start[j]) <= min(end[i], end[j])` decides any pair. Try every pair and count the ones that pass. Starting `j` at `i + 1` meets each pair once.

The picture below runs this on the fourth example. Watch the two pairs that only touch: they turn green too.

<figure data-figure="every-pair"></figure>

This is O(n²) time and O(1) space. With 100,000 intervals there are about 5 billion pairs, which is too slow.

## Count the gaps and subtract

Two intervals can overlap in many ways, but they can miss each other in only one: one ends strictly before the other starts. So count the pairs with a gap, and subtract them from all the pairs.

Take one interval and look at its start. The intervals it misses on its left are the ones that have already ended. How many is that? It is the number of ends before this start.

That count doesn't need to know which end belongs to which interval. So the starts and the ends can go in two separate lists, as the picture below shows.

<figure data-figure="one-start"></figure>

Now sort both lists. Take the starts from smallest to largest, and keep an index `j` on the first end that is not before the current start. The starts only grow, so an end that was passed once stays passed. `j` never moves back. Moving two indices forward through sorted lists like this is called two pointers.

The picture below walks the same example. Each step adds `j`, the number of ends before the start, to the gaps. Watch the orange cells: each row keeps the ones above it and can only add more.

<figure data-figure="walk"></figure>

There are `n × (n - 1) / 2` pairs in all. Here that is 10, and 6 of them have a gap, so 4 overlap.

### Why each gap is counted once

In a pair with a gap, one interval is clearly the later one. Its start comes after the other's end, so its start counts the pair. The earlier interval's start comes before both ends, so it doesn't. An interval never counts itself, because its own end is never before its start.

### The trap: touching

The comparison must be strict. An end equal to a start is a shared point, not a gap. The picture below uses `<=` instead, on four intervals that each touch the next. The answer is 3, but this version returns 0.

<figure data-figure="touch"></figure>

### Cost

Sorting the two lists takes O(n log n) time. The walk after it is O(n), because `j` moves forward at most `n` times in total. The sorted copies take O(n) space.

Keep the counts in 64 bits. When all 100,000 intervals are the same, the answer is 4,999,950,000, past the 32-bit limit.
