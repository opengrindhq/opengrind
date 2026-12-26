## Try every candidate line

If you know where the line is, the check is easy: flip each point and see whether a point is there. The hard part is that the line could be anywhere.

But the line must send the first point to some point of the set, perhaps to itself. So the line stands halfway between the first point's x and some point's x. That leaves at most `n` lines to try.

A point and its mirror are the same distance from the line. So their two x values always add up to the same `total`, twice the line's x. The mirror of `(x, y)` is `(total - x, y)`. Keep the points in a hash set, which answers "is this point here?" in about one step.

The picture below runs this on the fourth example. Each step stands one line, and stops at the first missing mirror.

<figure data-figure="every-line"></figure>

Every line that could work gets its turn, so no answer is missed. But each line may check nearly all the points before it fails. That is O(n²) time in the worst case, and O(n) space for the set.

## Fix the line from the outermost points

The first point could land anywhere. The two ends can't: a flip turns left into right, so the furthest left x must land on the furthest right x. The picture below finds both ends, then the one line that swaps them.

<figure data-figure="outer-points"></figure>

So `total` is the smallest x plus the largest x, and there is one line to check instead of `n`. The picture below checks it. Watch the arrows: they all cross the same line, and each one ends on a point of the set.

<figure data-figure="one-line"></figure>

### Why it's correct

Any line that works must swap the two ends, so no other line can work. If one mirror is missing, the answer is `false`, and there is nothing else to try. If every mirror is there, no two points share a mirror, so the flipped set is exactly the set we started with.

Copies of a point change nothing, because the set keeps each point once.

### The mistakes to avoid

A mirror keeps its height, so look up the whole point, not only its x. In the picture below, every x has a partner, and the answer is still `false`.

<figure data-figure="wrong-height"></figure>

The input isn't in order either. On `[[1, 0], [4, 0], [2, 0], [3, 0]]`, the first and last points put the line at 2, and the answer comes out `false`. The ends are 1 and 4, the line is at 2.5, and the answer is `true`.

That 2.5 is one more reason to work with `total`. Halving it and rounding down moves the line.

### Cost

One pass fills the set and finds the two ends. A second pass does one lookup for each point. That is O(n) time on average, and O(n) space for the set.
