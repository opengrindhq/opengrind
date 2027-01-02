## Scan each query

A zero can't tell on its own whether it counts. That depends on what the range holds on both sides of it, and the next query may cut the range somewhere else.

So take one query and walk its range from left to right. A zero before any 1 can never count. A zero after a 1 might, so let it wait. When another 1 comes, every waiting zero has a 1 on both sides, and they all count at once. Zeroes still waiting at the end of the range don't count.

The picture below runs this on the second example. Watch the orange zeroes: only a later 1 turns them green.

<figure data-figure="every-scan"></figure>

This is correct, but the zeroes at positions 1 and 2 are read by all three queries. With 100,000 positions and 100,000 long ranges, that is up to 10 billion reads. For `n` positions and `q` queries the time is O(n × q). The extra space is O(1).

## Prefix counts and nearest ones

Look at which zeroes turned green. They sit between the first 1 in the range and the last 1. Every zero there counts, and no zero outside does.

So a query needs two things: where its first and last 1 are, and how many zeroes lie between them. Both can come from lists made once, before any query.

### Find the outer 1s

For every position, store the nearest 1 at or after it. Walking from right to left, each entry is either the position itself or a copy of the entry on its right.

<figure data-figure="build-next"></figure>

A second walk, from left to right, stores the nearest 1 at or before each position (the previous 1) in the same way. It uses -1 for "no 1 found".

Now a query reads one entry at `l` and one at `r`. The picture below does this for the fourth example. If the next 1 after `l` is already past `r`, the range holds no 1 and the answer is 0.

<figure data-figure="outer-ones"></figure>

### Count without walking

The stretch from the first 1 to the last 1 has a known length. Take away its 1s, and the zeroes are left.

To count 1s in any stretch, store how many 1s come before each position. These running totals are called prefix sums.

<figure data-figure="build-ones"></figure>

The 1s in a stretch are the count just after its end, minus the count at its start. Each query is then two subtractions.

<figure data-figure="subtract"></figure>

### Why it's correct

A zero between the first and last 1 has those two on its sides, so it counts. A zero before the first 1 has none on its left. A zero after the last 1 has none on its right. So the stretch holds all the zeroes that count, and no others.

Two slips break it. Measuring from the first 1 to `r` counts the zeroes at the end too: on `nums = [1, 0, 0]` with the query `[0, 2]`, that gives 2, and the answer is 0. Skipping the check for a range with no 1 gives a negative count on `nums = [0, 0, 0]`.

### Cost

Three walks over the list take O(n) time. Each query then takes a fixed number of reads, so the total is O(n + q). The three stored lists take O(n) space.
