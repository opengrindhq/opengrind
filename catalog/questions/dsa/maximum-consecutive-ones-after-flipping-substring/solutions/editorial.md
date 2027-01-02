## Try every placement

One edit flips zeros in a single stretch of `k` characters. The hard part is where to put it. The stretch with the most zeros isn't always best, because the ones already around it count too.

The simplest way is to try every place. Put the stretch at the first character and build the edited string. Scan it for its longest block of ones. Then move the stretch one place right and do it all again.

The picture below does this on the fourth example, where `k` is 4. Watch the last column.

<figure data-figure="every-placement"></figure>

It is correct, because no placement is skipped. But each one scans the whole string. With 100,000 characters and `k` at 50,000, that is about 5 billion steps. The time is O(n²), and the edited string takes O(n) space.

Most of that scanning is repeated. Only the zeros can stop a block, so let's look at them alone.

## Window over the zero positions

Flip some zeros and look at the block they end up in. It grows left and right through the ones, until it meets a zero that was left alone or an edge of the string. So a block's length depends only on the two zeros just outside it.

<figure data-figure="one-block"></figure>

Which zeros can be flipped together? Those that fit in one stretch: from the first to the last, counting both, there are at most `k` characters.

So list the positions of the zeros and walk that list. Take in the next zero as the last of the group. While the group is too wide for one stretch, drop its first zero. Then measure the block between the nearest zeros left alone. To treat the edges the same way, put `-1` before the list and `n` after it.

A group like this, which takes in items on the right and drops them on the left, is called a sliding window. This one slides over the zeros, not over the characters.

In the picture below, watch the red zeros. The block always lies strictly between them.

<figure data-figure="zero-walk"></figure>

Four measurements settle it, and the best is 6.

### Why nothing is missed

Take any zero as the last one flipped. The window reaches as far back from it as one stretch allows, so no block with that last zero can be longer. A dropped zero never comes back, because every later zero is even farther from it.

Each length is also real. The group fits in one stretch, and `k` is never more than the length of the string, so the stretch can be placed over it. If it happens to cover one more zero, the block only gets longer.

One case needs its own line. With no zeros there is nothing to walk, and the answer is the whole length.

### The tempting mistake

It is easy to read `k` as a number of zeros to flip anywhere. On `s = "10101"` with `k = 2`, that flips both zeros and returns 5. But those zeros sit at positions 1 and 3, and a stretch of 2 can't cover both. The answer is 3.

### Cost

Finding the zeros is one pass. In the walk, each zero is taken in once and dropped at most once. That is O(n) time. The list of zeros can be as long as the string, so the space is O(n).
