## Try every pair of windows

The best place for one window is easy to find by counting. Two windows are harder, because a prize inside both is won only once. The two best single windows often overlap, so you can't just add their counts.

First, cut down the choices. Take any window and slide it right until it starts at the first prize it covers. It loses nothing, because it only leaves empty positions behind. So only starts at a prize matter.

Now try every pair of those starts. Add the two counts, then take away the prizes that both windows cover. The picture below does this for prizes at 2, 3, 3 and 6 with `k = 2`. Watch what gets taken away when the windows overlap.

<figure data-figure="every-pair"></figure>

It is correct, because no useful pair is skipped. But 100,000 different positions make 10 billion pairs. With `d` different positions, that is O(d² log n) time, where the `log n` is the binary search behind each count. The list of starts takes O(d) space.

## Best window to the left, then pair it with each window

The overlap is what makes pairs hard to add up. It turns out we never need it.

<figure data-figure="slide-apart"></figure>

This works for any overlapping pair. What only the later window covers begins right after the earlier one ends, and is no longer than one window. So the later window can start there and still cover all of it.

That leaves pairs that share nothing, and their counts simply add. Fix the later window, and ask for the best window that ends before it starts.

### Count each window

Start a window at each prize and count what it wins. As the start moves right, the end moves right too, so `r`, the first prize past the window, never goes back. This is called a sliding window. The picture below uses prizes at 1, 3, 8, 10, 10 and 12 with `k = 2`.

<figure data-figure="count-window"></figure>

### Keep the best so far

The later window doesn't care which partner it gets, only how many prizes that partner wins. So `best[j]` keeps the largest count among starts 0 to `j`. This running best is called a prefix maximum.

<figure data-figure="record"></figure>

### Pair each later window

A partner starting at `p` ends at `p + k`. To end before the later window, it needs `p < xs[later] - k`. The positions are sorted, so a binary search finds the last prize that qualifies. One look at `best` there replaces a check of every earlier window.

<figure data-figure="pair-up"></figure>

### Why nothing is missed

Some best pair shares no position, and each of its windows that wins anything can start at a prize. If one window wins everything, the other just adds 0. When its later window has its turn, `best` covers every partner that fits, so the total is at least as large. No total is too large, because the two windows never share a prize.

### The traps

The limit is strict. A partner that starts exactly at `xs[later] - k` ends on the later window's first prize. Allow it, and the example above gives 3 + 3 = 6, with the prizes at 10 counted twice. The answer is 5.

When no partner fits, add 0. In Python, `best[-1]` reads the last box instead of failing, so a single prize would be won twice.

### Cost

In the counting pass, `r` moves at most `n` times in all. The record takes one more pass. Then each of the `n` starts does one binary search, so the time is O(n log n). The two rows, `cnt` and `best`, take O(n) space.
