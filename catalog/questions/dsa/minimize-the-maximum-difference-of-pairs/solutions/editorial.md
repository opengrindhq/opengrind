## Table over the sorted values

Any value could pair with any other, and a value used in one pair is lost to the rest. So a good pair here can force a bad one elsewhere.

Sorting removes most of the choice. Once the values are in order, only neighbours need to pair. If two pairs cross or sit one inside the other, take the same four values in order: pair the first two, and the last two. If an unused value sits inside a pair, swap it in for the far one. Neither change makes the widest gap larger.

So let the values in one at a time, smallest first. Each new value has two choices. It stays alone, or it pairs with the value just before it. For every number of pairs, keep the smallest widest gap so far.

The picture below does this for the fourth example. A box holds the smallest widest gap for its row and its number of pairs. Blue is the box used when the value stays alone. Orange is the one a new pair builds on, from before its two values came in.

<figure data-figure="fill"></figure>

It is correct, because both choices are tried for every value. Building answers from smaller ones like this is dynamic programming.

There is a box for every value and every number of pairs. That is O(n log n + n × p) time, with the sort. The sorted copy and three rows of boxes take O(n) space. With 100,000 values and 50,000 pairs that is 5 billion boxes, which is too slow.

## Search on the gap, with a greedy count

Choosing pairs with no target is hard. So name a limit first, and ask a smaller question: if no gap may be wider than this, how many pairs can we make?

Sort the values once, then walk from the left. If a value and the next one fit the limit, pair them and step past both. If not, the first one stays alone. The picture below does this for three limits.

<figure data-figure="count-pairs"></figure>

Pairing as soon as we can is always safe. Any set of neighbour pairs can swap its first pair for the earliest one that fits, and it loses nothing. That pair adds one and leaves the most values for later. Always taking the choice that is safe right now is called a greedy walk.

Now look at what one answer tells us. If a limit works, the same pairs fit every bigger limit. If it is too small, every smaller limit is too small as well. So one check settles a whole side.

Keep `low` and `high`, with the answer always between them. Start at 0 and at the gap from the smallest value to the largest. Check the middle limit.

- If it works, no bigger limit can be the smallest. Move `high` onto `limit`, which may be the answer.
- If it doesn't, `limit` and everything below it are too small. Move `low` to `limit + 1`.

Stop when the two meet. Watch the crosses in the picture below.

<figure data-figure="halve-limits"></figure>

Halving a range of possible answers like this is called binary search on the answer.

### Why nothing is missed

A limit is crossed out for one of two reasons. It is too small, or a smaller limit also works. The answer is neither, so it is never crossed out.

### Three traps

- **Using a value twice.** On `overlap-trap`, 1 with 2 and 2 with 3 both have a gap of 1. Counting both returns 1, but the answer is 97.
- **Taking the smallest values.** On `far-first-trap`, the two smallest are 1 and 100. The answer is 1, further along.
- **Walking the list unsorted.** On `unsorted-chain`, no two values standing side by side are 10 apart. Walking the list as it stands, even with absolute gaps and the full spread as `high`, returns 20, but the answer is 10.

### Cost

Sorting takes O(n log n). Each check walks the values once, and the range halves each time, so a range of a billion needs about 30 checks. That is O(n log n + n log C) time, where C is the largest value. The sorted copy takes O(n) space.
