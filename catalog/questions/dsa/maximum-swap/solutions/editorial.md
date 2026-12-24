## Try every swap

You get one swap. It moves two digits, so a gain in one place is a loss in another. That makes it hard to see at a glance which two to pick.

The direct way is to try every pair of positions. Make the swap, read the digits back as a number, and keep the largest. Start with `num` itself as the best, because leaving it alone is allowed too.

The picture below runs this on `972747`. The grid holds the number each swap makes. Its row and column are the two positions swapped, and each step tries one row.

<figure data-figure="every-swap"></figure>

It is correct, because no swap is skipped. Nine digits, the most `num` can have, make only 36 pairs. In general `d` digits make about d² / 2 pairs, and reading a number back takes `d` steps. That is O(d³) time and O(d) space.

It is fast enough here. But look at the grid: only one row held a number better than `num`. We should be able to find that row without building the others.

## Last occurrence of each digit

A gain in an earlier place is worth more than anything that happens after it. So we want the leftmost position that a swap can raise.

A position can be raised only if a bigger digit comes after it. So walk from the left and ask one question at each position: is a bigger digit still to come?

To answer it quickly, first write down where each digit appears last. The picture below fills ten slots, one for each digit. Watch slot 7 change as more 7s turn up.

<figure data-figure="last-places"></figure>

Now walk from the left. At each position, read the slots of the bigger digits, from 9 down. The first slot that points further right gives the digit to bring in. Swap, and stop. Taking the best move at the first chance, and never going back, is called a greedy method.

The picture below runs the walk over the same grid. Watch whole rows go: a row is ruled out by one look at the slots.

<figure data-figure="first-gain"></figure>

### Why the first gain is the best one

- **Earlier positions can't gain.** The walk passed them because nothing after them is bigger.
- **Later positions gain less.** A swap further right leaves the small digit in this place. The swap we make puts a bigger one there.
- **The biggest later digit wins.** This is the first place that changes, so the digit put here decides.

### Why the last copy

The bigger digit may appear more than once. Every copy gives the same gain at the front. What differs is where the small digit lands. The picture below takes the first copy instead of the last.

<figure data-figure="earlier-copy"></figure>

The small digit costs least when it lands furthest right. The slots keep only the last position, so they give the right copy by themselves.

Another near miss is to look for the biggest digit in the whole number. On `912` that finds the 9 already in front, and swaps it back to make `192`. The answer is `921`. Only digits after the position count.

### Cost

One walk fills the slots. The second walk reads at most nine slots at each position. That is O(d) time for `d` digits. The slots are always ten, but the digits themselves are copied so two can be swapped, so the space is O(d).
