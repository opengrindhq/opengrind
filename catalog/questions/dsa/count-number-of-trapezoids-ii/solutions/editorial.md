## Test every four points

A parallel pair can point any way, so we can't just look along rows. The same four points may also hold two parallel pairs, and must still count once.

The simplest way is to take every set of four points. Four points split into two pairs in three ways. If some split gives two parallel segments on different lines, the set is a shape we want.

Two segments are parallel when their steps keep the same ratio. Cross-multiplying checks that without dividing, so a vertical segment is no trouble.

The picture below tests every set of the fourth example. Watch the sets with two parallel pairs: they still add 1.

<figure data-figure="every-four"></figure>

It is correct, because no set is skipped. But 500 points make about 2.6 billion sets. That is O(n⁴) time and O(1) space, far too slow.

## Pairs by direction

Turn it round. Don't pick four points and look for parallel sides. Pick the parallel sides, and the four points come with them.

Two segments with the same direction, on different lines, always make a shape we want. They share no point, and no three of their four ends are on one line. So we only need to count such pairs.

### Two labels for each segment

Every two points make a segment. Give it two labels:

- **Its direction.** Take the step across and up, and divide both by their greatest common divisor, the largest number that divides both. Then turn it to point right, or straight up.
- **Its line.** For direction `(a, b)`, work out `b × x − a × y`. Every point on the line gives the same number, and a different parallel line gives a different one.

The picture below labels every segment. Watch the blue cells. The same direction is a partner only when the line number differs.

<figure data-figure="label-segments"></figure>

### Count the pairs

A hash map, a store that finds a key at once, keeps how many segments each direction has on each line.

Say a direction has `t` segments. Matching each with each gives `t × t`. A line with `k` segments accounts for `k × k` of those matches, and they make no shape. Take them away, and halve what is left, since each pair came up twice.

<figure data-figure="count-directions"></figure>

The total is 5, but the answer is 3. Two shapes are parallelograms, and each was counted once for each pair of parallel sides.

### Take the extra counts back

A parallelogram's diagonals cut each other in half. And when two segments with different directions have the same middle, their ends always make a parallelogram. So counting such pairs counts each parallelogram exactly once.

A second hash map groups the segments by middle. We keep the sum of the two ends, which is twice the middle, so there are no fractions.

<figure data-figure="take-back"></figure>

### Why the count is right

A trapezoid with one parallel pair is counted once and never taken back. A parallelogram is counted twice and taken back once. Nothing else is counted at all.

Four near-misses fail:

- **No take-back.** The rectangle `[[0, 0], [3, 0], [3, 2], [0, 2]]` gives 2. The answer is 1.
- **Same line kept.** On `[[0, 0], [1, 1], [2, 2], [0, 4]]`, three segments lie along one line. Pairing them gives 3, but the answer is 0.
- **Steps not divided.** On `[[0, 0], [4, 0], [1, 2], [3, 2]]`, the steps `(4, 0)` and `(2, 0)` look different. The one trapezoid is missed.
- **Same middle, same direction.** On five points in a row, two segments can share a middle along one line. They are no diagonals. Taking them back gives -3, not 0.

### Cost

There are `n(n − 1) / 2` segments, 124,750 for 500 points. Each takes one greatest common divisor, a few quick steps, and two updates. That is O(n²) time, treating the divisor as constant work. Both hash maps hold at most one entry for each segment, so the space is O(n²).

With all 500 points on one line, one direction holds all 124,750 segments, and its square is about 15.6 billion. That is more than a 32-bit integer holds, so use 64 bits.
