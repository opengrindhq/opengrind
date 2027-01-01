## Add one strip at a time

The curve goes up and down, so no single width and height give its area. We need smaller pieces that are easy to measure.

Cut the ground into strips 1 wide. Every point has an integer `x`, so the height can't change inside a strip. A strip's area is 1 times its height, which is just the height.

So walk `x` from the first point to the last. For each strip, find the flat edge above it and add that edge's height. The edges come in order of `x`, so we only ever move forward through them.

The picture below runs this on the first example. Watch which height each strip gets.

<figure data-figure="strips"></figure>

This is correct, because the strips cover all the ground once. But the work depends on how wide the curve is, not only on how many points it has. The test `wide-gaps` has 4 points and 1,000,001 strips. With `n` points and a width of `w`, that is O(n + w) time and O(1) space.

## Sweep the flat edges

Look at the strips under one flat edge. They all have the same height, so we add the same number again and again.

The picture below joins them into one rectangle.

<figure data-figure="one-rectangle"></figure>

So one multiplication measures the whole edge: its width times its height. The width is `xs[i + 1] - xs[i]`, and the height is `ys[i]`.

A vertical edge needs no special case. Both its points have the same `x`, so its width is 0 and it adds 0.

Now walk the edges from the first point to the last and add up their areas. In the picture below, watch the blue area grow at a flat edge and stay the same at a vertical one.

<figure data-figure="sweep"></figure>

### Why nothing is missed

`xs` never goes down, so the curve never turns back over ground it has passed. The flat edges sit side by side and cover the ground from the first `x` to the last. No ground is counted twice, and none is left out.

It is tempting to assume that flat and vertical edges take turns, and to move two points at a time. But two flat edges can follow each other. The picture below runs that version on the test `all-equal`, where it returns 49 and the answer is 63.

<figure data-figure="every-other"></figure>

### Keep the total in 64 bits

The answer can reach about 1,000,000 × 10,000, which is 10 billion. A 32-bit integer holds about 2.1 billion. One edge alone can pass that, so in C++ and Java the multiplication must be done in 64 bits too. The test `wide-gaps` catches this.

### Cost

There are `n - 1` edges, and each takes one subtraction, one multiplication and one addition. That is O(n) time, however wide the curve is. Only the running total is stored, so it is O(1) space.
