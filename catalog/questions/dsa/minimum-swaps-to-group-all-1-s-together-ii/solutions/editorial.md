## Count every run

The ones can gather anywhere on the circle, and any two entries can be swapped. That looks like endless ways to try. But one thing is fixed: the length of the finished block.

Call the number of ones `ones`. The finished block holds all of them and nothing else, so it is exactly `ones` long. All we choose is where it starts.

Now price one start. Every zero inside the block has to leave, and for each zero inside there is a one left outside. One swap trades the two. **So a start costs `ones` minus the ones already inside.** The fullest block is the cheapest.

On a circle, a block can start at any position. One that runs past the last position carries on at the first. In code, position `i` past the end is `i % n`.

So try every start and count the ones inside. The picture below does this for `nums = [1, 1, 0, 0, 1, 0, 1]`, which has 4 ones. Watch the last three rows, where the block wraps.

<figure data-figure="every-block"></figure>

It is correct, because no start is skipped. But every block is read in full. With 100,000 entries and 60,000 ones, that is 6 billion reads. The time is O(n × k), where `k` is the number of ones, and the space is O(1).

## Slide one window round the circle

Look at two rows of that grid, one above the other. They share almost everything. Moving the block one place brings one entry in and lets one go. **So the new count is the old count, plus the entry that joins, minus the one that leaves.**

A stretch of fixed length that moves along a list like this is called a sliding window. Count the first block in full, then slide it past every other start. The entry that joins sits at `(start + ones - 1) % n`, so the block wraps by itself.

The picture below runs it on the same circle. Watch how few entries are orange now.

<figure data-figure="slide"></figure>

The fullest block starts at position 4 and wraps round to position 0. It holds 3 of the 4 ones, so the answer is 4 − 3 = 1.

### Why nothing is missed

The finished block must start somewhere, and the slide counts all `n` starts. One swap can bring at most one more one into a block, so no start costs less than its missing ones. That many swaps is always enough, because each missing one is outside, ready to trade with a zero inside.

With no ones there is nothing to group, so the code returns 0.

### The trap

**Stopping at the last position.** On a straight row, the slide ends when the block touches the last entry. On a circle, the starts after that count too. The picture below leaves them out.

<figure data-figure="never-wraps"></figure>

It answers 2, but one swap is enough. On `[1, 1, 1, 0, 1, 1]` the same slip answers 1, though the ones already sit together round the end.

### Cost

Counting the ones reads each entry once. The slide then takes `n - 1` steps, each a single addition and subtraction. That is O(n) time. Only a few numbers are kept, so the space is O(1).
