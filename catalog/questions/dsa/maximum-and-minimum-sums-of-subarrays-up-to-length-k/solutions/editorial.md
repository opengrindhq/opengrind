## Extend every part from each start

One largest value and one smallest value are easy to find. But an array has a part for every start and every end, and each needs both.

The simplest way is to visit every part. Fix a start and take in one more value at a time, up to `k` values. Only the new value can change the largest or the smallest so far, so each part takes two comparisons.

The picture below does this on the fourth example, where `k` is 3. Each grid has a cell for every part: the row is the start, the column the end.

<figure data-figure="every-part"></figure>

It is correct, because no part is skipped. But 80,000 values with a large `k` have about 3 billion parts. That is O(n k) time and O(1) space, which is too slow.

## Count each part by its largest and smallest values

Look at the finished grids. In the first one, a single 6 fills five cells that sit together. So don't ask which value is the largest of a part. **Ask how many parts a value is the largest of.** Then one product, value × count, adds them all.

The largest and the smallest values can be added up apart, one grid at a time.

### Count the starts

A value stays the largest as its part grows left, until a bigger value stops it. So its starts reach back to the nearest bigger one. An equal value must stop it too, or a part with two equal largest values would count twice.

To find what stops each value, keep a stack of the values that could still stop a later one. When a value arrives, pop everything smaller. The new value is bigger and closer to all that follows, so a popped value can never matter again.

The picture below scans once for the largest values, then once more for the smallest, with the comparison flipped. Watch the second 6 pop the 3 and stop at the first 6.

<figure data-figure="count-starts"></figure>

The values on the stack stay in order, so it is called a monotonic stack.

### Count the ends

The ends are the same scan from the other side, with one difference: an equal value doesn't stop the reach here. So the first 6 runs past the second one.

<figure data-figure="count-ends"></figure>

### Keep only the parts that fit in k

Without a limit, any start goes with any end, so the count would be starts × ends. Here a part of more than `k` values must not count.

A part goes `x` steps left of the value and `y` steps right. It fits when `x + y` is at most `k - 1`. All the pairs that fit make a triangle, and `pairs(m)` counts one in a single step: `(m + 1)(m + 2) / 2`.

Some of those pairs step too far left, and some too far right. Each group is a smaller triangle, so `pairs` counts it too. Take both off. A pair that goes too far both ways was taken off twice, so add it back once. This is called inclusion-exclusion.

<figure data-figure="count-pairs"></figure>

### Add up the blocks

Now each value fills all its cells at once. The parts it owns make a block of starts by ends, and the length limit cuts the corner off.

<figure data-figure="whole-blocks"></figure>

### Why every part is counted once

Take any part and its leftmost largest value. Nothing before it in the part is as big, and nothing after it is bigger. So the part's start and end are both within that value's reach. No other value in the part can claim it. The same holds for the smallest.

The tie rule needs exactly one side. On `nums = [3, 3, 3, 3]` with `k = 2`, the answer is 42. If equal values stop neither side, the code returns 60. If they stop both, it returns 24.

### Cost

In each scan, a position is pushed once and popped at most once. Counting the pairs for a value takes a fixed number of steps, whatever `k` is. So this is O(n) time. The counts and the stack take O(n) space.

The total can reach 6.4 × 10^15, so C++ and Java need a 64-bit integer, for `value * count` too.
