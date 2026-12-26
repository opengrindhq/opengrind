## Try every pair of cut points

A letter you need can sit behind letters you don't. So you can't tell which end to take by looking only at the two ends.

The picture below shows a rule that ignores this: take an end only if its letter is still needed. It runs on `s = "cbbacac"` with `k = 1`, and it gets stuck.

<figure data-figure="needed-ends"></figure>

The order of the takes doesn't matter, though. Only two numbers do: how many letters come from the left, and how many from the right. So try every pair, and keep the fewest minutes that give `k` of each letter.

Prefix counts make each check quick. They store how many of each letter the first `i` positions hold, for every `i`. A few subtractions then give what any pair collects.

In the picture below, the grid has a cell for every block that could be left over. Its row is where the block starts, and its column is where it ends. Each step settles one row.

<figure data-figure="every-cut"></figure>

It is correct, because no pair is skipped. But 100,000 letters make about 5 billion pairs. The time is O(n²), and the prefix counts take O(n) space.

## Grow and shrink the untaken middle

The insight: whatever you take from the ends, one block stays in the middle, and few takes means a long block.

Say the whole string holds `total` of a letter. You own at least `k` of it exactly when at most `total − k` stay in the block. So each letter has a limit, and we want the longest block within all three limits. If a letter's total is below `k`, return −1 before anything else.

Keep a window, the block from `left` to `right`, and a count of each letter in it. Take in one letter on the right. While that letter's count is over its limit, drop letters on the left. Then record the length.

In the picture below, watch the second `b` arrive. Dropping the `c` doesn't help, so a `b` has to go too.

<figure data-figure="window"></figure>

A window that grows on the right and shrinks on the left like this is called a sliding window. The longest block has 3 letters out of 7, so the answer is 7 − 3 = 4 minutes.

### Why nothing is missed

- **Dropping the left letter.** The window is over a limit. The same start with a later end holds at least as many of every letter, so that start is finished.
- **Stopping the drops.** Every start before `left` is finished, and the window now fits. A later start with the same end gives a shorter block, so it can't win.

Only the letter that just came in can be over its limit. The window was within all three limits before it arrived.

### The traps

Drop letters in a loop, not once. In the picture, one drop leaves two `b`s in the window, and that version returns 2 instead of 4.

Check the totals first. On `s = "ab"` with `k = 1`, the limit for `c` would be −1. No `c` ever arrives to break it, so without the check the code returns 2 instead of −1.

A block may also be empty, or the whole string. When `k` is 0 every letter may stay, and the answer is 0.

### Cost

There is a loop inside a loop, but `left` never moves back. Each letter comes into the window once and leaves at most once. That is at most `2n` moves, so the time is O(n). Three totals, three limits and three counts are kept, whatever the length, so the space is O(1).
