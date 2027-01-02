## Check every pair

A tall mountain can hide a peak that stands far from it. So a mountain's near neighbours are not enough to tell whether it is visible.

The simplest way is to ask every other mountain. Each slope drops one unit for every unit we move sideways. So a mountain with its peak at `(px, py)` is `py - |x - px|` high right at `x`. If that is at least `y`, the peak at `(x, y)` is hidden.

The picture below does this for seven mountains. Watch the rows of the grid: a visible mountain costs a whole row of checks.

<figure data-figure="every-pair"></figure>

It is correct, because it applies the rule to every pair that matters. A mountain never checks itself, or every mountain would be hidden.

But 100,000 visible mountains need about 10 billion checks. That is O(n²) time and O(1) space, which is too slow. Each search starts from nothing and learns nothing for the next one.

## Sort the bases and sweep

All slopes are equally steep. So we can forget the heights and look only at the ground.

<figure data-figure="bases-tell"></figure>

A mountain is hidden exactly when another mountain's base holds its whole base, ends included. A base runs from `left = x - y` to `right = x + y`.

Now read the bases in order of `left`. Every base already read starts no later than the next one. So one of them holds the next base exactly when it also ends at the same place or further right. The furthest right end so far answers that alone.

Two details finish the rule. When two left ends are equal, the longer base goes first. And we count how many mountains share each base, because the same base means the same peak.

Then sweep once over the different bases:

- **The base goes past the furthest right end, and one mountain has it.** Count that mountain.
- **Otherwise** it is hidden, by an earlier base or by its own copy.

Either way, move the furthest right end up if this base goes past it. The picture below runs this on the same seven mountains.

<figure data-figure="sweep"></figure>

The first approach made 26 checks on this list. The sweep looks at six bases, once each. Walking sorted ranges with a running maximum like this is called a sweep.

### Why nothing is missed

A base that comes later can't hold one we have counted. It starts later, or it starts at the same place and is shorter. So a count never has to be taken back.

### Three near misses

**Equal left ends in the wrong order.** Plain sorting of pairs puts the shorter base first. The sweep then counts it before it meets the base that holds it.

<figure data-figure="shorter-first"></figure>

**Counting copies as one mountain.** On `[[2, 2], [2, 2], [5, 1]]` that returns 2. The twins hide each other, so the answer is 1.

**Skipping copies entirely.** In the sweep's picture, the twins are not counted, but they still hide the mountain at `(12, 1)`. If the furthest right end doesn't move for them, the sweep counts that mountain and returns 3.

### Cost

Sorting takes O(n log n) time, and the sweep adds O(n). The bases and their counts take O(n) space.
