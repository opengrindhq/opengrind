## Search the leaves for each position

The frog waits for the last position to get its first leaf. But we don't know which position that will be.

The simplest way is to ask about each position in turn. Read the leaves from second 0 until one lands on it. That is the second the position becomes covered, and it stays covered.

Do this for every position from 1 through `target`, and keep the latest of those seconds. By then, every position has a leaf. If one search finds no leaf, return -1.

The picture below runs this on the first example. Each row is a position. Watch each search start again at second 0.

<figure data-figure="each-position"></figure>

This is correct but slow. Five leaves took eight looks, because the same leaves are read again for each position. With 100,000 leaves and 100,000 positions, it can take about 5 billion looks. That is O(N × target) time, with O(1) extra space.

## Scan once with a marker per position

One leaf can only change one position: the one it lands on. So we can read each leaf once and update that position right away.

Keep a marker for each position, which says whether it has a leaf yet. Also keep `remaining`, the number of positions still empty. It starts at `target`.

For each leaf, there are three cases:

- It lands on an empty position. Mark the position and take 1 off `remaining`.
- It lands on a position that already has a leaf. Nothing changes.
- It lands past `target`. The frog doesn't need it, so ignore it.

When `remaining` reaches 0, return the current second. The picture below walks the same leaves. Watch the count in the last row: it falls only when a new row turns green.

<figure data-figure="one-scan"></figure>

### Why it's correct

`remaining` goes down once for each position, at its first leaf. So it is 0 exactly when every position has a leaf. We read the seconds in order, so the first time it reaches 0 is the earliest. One second before, the position just filled was still empty.

If the leaves run out first, some position never got one. The second example ends this way, so the answer is -1.

<figure data-figure="no-leaf"></figure>

### The mistake to avoid

It is tempting to count the different positions seen and stop at `target` of them. That also counts leaves past the target. The picture below shows it on `leaves = [5, 1, 2]` with `target = 2`. It returns 1, but position 2 gets its leaf at second 2.

<figure data-figure="counts-too-much"></figure>

Repeated leaves cause the same kind of error. On `leaves = [2, 2, 2, 1]` with `target = 2`, taking 1 off for every leaf returns 1. The right answer is 3.

### Cost

Making the markers takes `target` steps, and each leaf takes constant work. That is O(N + target) time. The markers take O(target) space.
