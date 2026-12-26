## Shift until the last bit is 1

The answer is easy to see on paper and hidden in the number itself: 12 doesn't say where its ones are.

The plain way looks at one bit at a time, from the right. If the last bit is 0, shift the number right, which drops that bit, and add 1 to the position. Stop at the first 1.

The picture below runs it on 12.

<figure data-figure="scan"></figure>

Only zeros are ever shifted away, so the first 1 we meet is the rightmost set bit. `n` is at least 1, so there always is one, and the loop ends.

Start the position at 1, not 0. The test `one` catches that slip: its only bit is already at position 1.

The loop looks at one bit per pass. `n` has at most 30 bits, so it makes at most 29 shifts. The time is O(log n), because a number has about log n bits. The space is O(1).

### Don't fix the number of looks

It is tempting to look at the first 16 positions only, since most numbers are small. The picture below shows it on the test `bit-seventeen-trap`.

<figure data-figure="too-short"></figure>

## Find the bit without a loop

The loop spends its time walking over zeros. We can skip the walk if we have a second number that shares exactly one 1 with `n`: the rightmost set bit. An AND of the two then keeps that bit and nothing else.

The negative of `n` is that number. A computer makes it by flipping every bit and adding 1, a form called two's complement. The picture below builds it for 12, one row at a time. Watch where the carry stops.

<figure data-figure="survivor"></figure>

This works for every `n` above zero, because the carry always stops at the rightmost set bit:

- To its right, `n` has only zeros, so `-n` has only zeros too.
- At the bit itself, both have a 1.
- To its left, the carry never arrives, so every bit stays flipped and the two never share a 1.

If the last bit is already 1, as in 7, there are no zeros to carry through. Adding 1 changes that bit alone, and the answer is 1.

Now `n & -n` has a single set bit. Its length in binary, the bit length, is that bit's position. Python has a call for it. Java and JavaScript count the zeros in front and subtract from 32. In C++ we count shifts until nothing is left.

### Two near misses

Skipping the AND and taking the bit length of `n` itself counts from the wrong end. The picture below shows it on the test `five`.

<figure data-figure="wrong-end"></figure>

The other slip is `n & (n - 1)`. It clears the rightmost set bit and keeps the rest. On `example-1` that leaves 8, whose bit length is 4, but the answer is 3.

### Cost

There is one negation, one AND and one bit length. An integer here has a fixed 32 bits, so the time is O(1), and so is the space. C++ still loops to read the bit length, at most 30 times.

The saving is small: at most 29 shifts. For this question either version is fast enough. Keeping one bit with a single AND is worth knowing because other bit questions use it as a step.
