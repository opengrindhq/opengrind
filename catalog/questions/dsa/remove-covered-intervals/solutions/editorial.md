## Compare every pair

An interval can be covered by any other one, near it in the list or far away. So looking at one interval on its own tells us nothing.

The simplest way is to ask everyone. For an interval `[a, b]`, look through the others for one that starts at or before `a` and ends at or after `b`. If there is one, `[a, b]` goes. If there is none, it stays.

The picture below does this for six intervals. Watch the rows of the grid: a bar that stays costs a whole row of checks.

<figure data-figure="every-pair"></figure>

It is correct, because it applies the rule to every pair that matters. An interval never checks itself, or it would always be covered.

With 1,000 intervals that is about a million checks at most, which still runs in time. In general it is O(n²) time and O(1) space. The waste is that each interval starts its search from nothing.

## Sort by start, then scan with the furthest end

The rule has two halves: the cover must start early enough and end late enough. If we read the intervals in order of start, the first half takes care of itself.

<figure data-figure="one-number"></figure>

Every interval already read starts no later than the next one. So the next one is covered exactly when some earlier end reaches its end. The furthest end seen so far answers that alone.

So sort by start, and when two starts are equal, put the longer interval first. Then scan once, keeping the furthest end:

- **The interval ends past it.** Nothing before it covers it. Count it, and move the furthest end up to its end.
- **It ends at it or before it.** It is covered, so skip it.

The picture below runs this on the same six intervals. Watch whether each bar goes past the red line.

<figure data-figure="walk"></figure>

The first approach made 23 checks on this list. The scan makes six, one for each interval. This running maximum of the ends replaces all the other searches.

### Why nothing is missed

An interval that comes later can't cover one we have counted. It starts later, or it starts at the same place and is shorter. So a count never has to be taken back.

A dropped interval can be forgotten too. Whatever it covers, the interval that covers it covers as well.

### Two near misses

**Equal starts in the wrong order.** Plain sorting of pairs puts `[1, 3]` before `[1, 5]`. The picture below shows what the scan does then: it counts the short one before it meets its cover.

<figure data-figure="shorter-first"></figure>

**Looking only at the interval just before.** In `[[1, 10], [2, 3], [4, 5]]`, `[4, 5]` is not covered by `[2, 3]`. It is covered by `[1, 10]`, two places back. Comparing neighbours returns 2, but the answer is 1.

### Cost

Sorting takes O(n log n) time, and the scan adds O(n). The sorted copy takes O(n) space.
