## Undo one move at a time

From the start, every point leads to two new ones. After 30 moves that is about a billion move orders, and the target may be much further away. Which order is the right one?

Ask the opposite question: which move came last? Both coordinates are at least 1, so adding `y` to `x` always leaves `x` the larger. Adding `x` to `y` always leaves `y` the larger. So the larger coordinate is the one that just changed, and the smaller one is what was added to it.

That means every point has only one possible undo: take the smaller coordinate away from the larger. If the two are equal, no move made this point, and there is nothing to undo.

The picture below undoes the moves from `(10, 7)`, looking for the start `(1, 1)`. Each coordinate is a row of boxes. Watch the longer row: each undo cuts the shorter row's length off its end.

<figure data-figure="one-at-a-time"></figure>

Stop with `true` when the point equals the start. Stop with `false` when a coordinate falls below its start, because undoing never makes it larger again.

This is correct, but slow. To go from `(1, 1)` to `(10⁹, 1)` takes almost a billion undos, each cutting off 1. That is O(tx + ty) time in the worst case, and O(1) space.

## Undo many moves at once with a remainder

In the picture above, 3 was cut off `y` twice in a row: 7, 4, 1. Cutting the same number off for as long as it fits leaves the remainder, so `7 % 3 = 1` does both undos at once.

But could the jump skip the start? Not while both coordinates are above their starts. The smaller one must still shrink later. That can only happen once the other coordinate drops below it. So the larger one must lose every copy that fits, and stopping earlier can't help.

The picture below runs this on the same example. The first two steps are jumps, and the last one checks a gap.

<figure data-figure="in-one-jump"></figure>

### The last run

Once one coordinate is at its start, the jumps must stop. That coordinate may not shrink again, so only the other one can change, by the same amount each time. It must be above its start, by a whole number of those steps.

The picture below shows a gap that fails, with the start `(2, 1)` and the target `(2, 4)`.

<figure data-figure="gap-too-uneven"></figure>

If the loop ends and neither coordinate is at its start, the answer is `false`. One has dropped below its start, or the two are equal with no undo left.

This way of shrinking two numbers by remainders is Euclid's algorithm, the one that finds a greatest common divisor.

### The traps

A matching coordinate is not enough. From `(2, 1)` to `(2, 4)`, `x` matches, but the gap of 3 is not a whole number of 2s.

One jump too many also fails. From `(8, 5)` to `(13, 5)`, `y` is already at its start. Jumping gives `13 % 5 = 3`, past the 8 we wanted. The gap is `13 - 8 = 5`, exactly one step, so the answer is `true`.

### Cost

A remainder is always less than half of the number it replaces. So each jump more than halves one coordinate, and a billion can be halved only about 30 times. That is O(log max(tx, ty)) time. Only a few numbers are kept, so space is O(1).
