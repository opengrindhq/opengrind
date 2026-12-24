## Check the recent window

A pair has to pass two tests at once: close in position and close in value. The first is easy. For each number, only the `index_diff` numbers just before it matter. That stretch is called the window.

So compare each number with everything in its window, and stop at the first pair at most `value_diff` apart. The picture below does this on the fourth example, one pair at a time.

<figure data-figure="compare-each"></figure>

It is correct, because every pair close enough in position gets compared. But the window can be as long as the list. With 100,000 numbers that is about 5 billion comparisons. The time is O(n·k), where k is `index_diff`, and the space is O(1).

Most of those comparisons are with numbers nowhere near the right value. We want to go straight to the few that could be.

## Buckets of recent values

Write the integers in rows of `value_diff + 1`, like weeks on a calendar. Two numbers in the same row are never more than `value_diff` apart. Two numbers that are two rows apart always are. So a close partner can only be in a number's own row or in the row on either side.

Each row is called a bucket. The bucket of `x` is `x` divided by the width, rounded down. A hash map, which finds a stored key in one step on average, holds the number kept in each bucket.

For each new number, look in three buckets:

- **Its own.** If a number is there, the answer is `true`, with nothing to compare.
- **The one below and the one above.** A number there may or may not be close enough, so compare the two.

If nothing matches, keep the new number in its bucket. Then remove the number that is too far back for the next position.

In the picture below, watch the 12. The 9 is close enough to it in value, but it has already been removed.

<figure data-figure="three-rows"></figure>

That walk ends with two numbers in one bucket. A pair can also sit across two buckets, as in the first example, `[8, 2, 14, 5]`. Here the 14 finds an 8 next door that is too far away. Then the 5 finds a 2 that is close enough.

<figure data-figure="next-door"></figure>

### Why nothing is missed

The map holds exactly the numbers in the window. A bucket never needs two of them: when a second number arrives, the pair is found and we stop. And any partner is in one of the three buckets we check.

Removing old numbers matters. On `[7, 3, 9, 7]` with `index_diff = 2` and `value_diff = 0`, a map that keeps everything pairs the two 7s. They are 3 positions apart, so the answer is `false`.

Round down for negative numbers too. With a width of 2, rounding toward zero puts -1 and 1 in the same bucket, though they are 2 apart. Rounding down puts them in buckets -1 and 0.

### Cost

Each number is added once, removed at most once, and checks three buckets. That is O(n) time on average. The map never holds much more than one window, so the space is O(min(n, k)).
