## Split by sign

Comparing 7 with 12 is easy. Negative numbers are where people slip, because 9 is greater than 4 but -9 is not greater than -4.

A careful first try handles the signs one case at a time:

- **Only one number is below zero.** The other one is greater.
- **Neither is below zero.** The number farther from zero is greater.
- **Both are below zero.** The rule turns around: the number nearer to zero is greater.

The picture below follows this on the second example, `a = -4` and `b = -9`. Watch the grid: the two signs pick the rule, then the distances settle it.

<figure data-figure="sign-cases"></figure>

This is correct, because every pair of signs has its own rule. It takes a fixed number of checks, so it is O(1) time and O(1) space.

But it is four rules for one small question. Each one is a chance to slip. We want one rule that needs no cases.

## Direct comparison

Look at the number line again. Every step to the right adds one, on both sides of zero. So "greater" always means "further right", whatever the signs are.

The `>` operator already answers that question for negative numbers, zero and positive numbers. The sign cases were doing its work by hand.

So compare once. If `a >= b`, return `a`. Otherwise `b` is greater, so return `b`.

The picture below does this for the same two numbers. The blue cells are all the numbers greater than `a`. Watch whether `b` is in them.

<figure data-figure="compare-once"></figure>

It was not, so the answer was `a`. In the next picture, with `a = -7` and `b = 3`, it is. The signs differ this time, but the code does nothing new.

<figure data-figure="compare-other"></figure>

### Why it is correct

The code returns one of the two numbers, and the other is never greater than it. That is exactly what the question asks for.

If the two are equal, as in the third example, `a >= b` holds and the code returns `a`. Both hold the same value, so either would do.

### The trap

It is tempting to return the number with the larger size, ignoring the sign. The picture below tries that idea on the same `-7` and `3`.

<figure data-figure="farther-from-zero"></figure>

Distance from zero says how far a number is, but not on which side. It agrees with the real order only when neither number is below zero.

### Cost

There is one comparison, however large the numbers are within the limits. That is O(1) time. Nothing extra is stored, so it is O(1) space.

Most languages have this built in, as `max(a, b)` or `Math.max(a, b)`. It makes the same comparison.
