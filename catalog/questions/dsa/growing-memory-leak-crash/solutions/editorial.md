## Take one bit at a time

The rule is easy to follow by hand. The hard part is the size: the two sticks can hold over four billion bits together.

Start with the plainest way. At each second, pick the stick with more free bits, or stick 1 on a tie. Then take that second's bits from it, one by one.

The picture below runs the third example, where both sticks have 6 bits. Watch how many steps in a row use the same stick.

<figure data-figure="bit-by-bit"></figure>

This is correct, because it does just what the rule says. But it takes one step per bit, so O(memory1 + memory2) time. Billions of steps are too slow. It keeps only a few counts, so the space is O(1).

## Simulate second by second

The stick is chosen once per second, and it gives all of that second's bits. So one subtraction can do the whole second.

The picture below runs the same example, one second at a time. Watch the last step, where the program crashes.

<figure data-figure="by-second"></figure>

The loop runs while the fuller stick has at least `second` free bits. Each pass does two things:

1. Take `second` bits from stick 1 if `memory1 >= memory2`, or else from stick 2.
2. Add 1 to `second`.

When the loop ends, `second` is the crash second, and the two counts are what is left.

### Few seconds, even for the largest sticks

Each second needs more than the one before, so the bits run out faster and faster. The next picture counts the bits that the first four seconds need.

<figure data-figure="staircase"></figure>

So `k` seconds need `k × (k + 1) ÷ 2` bits, which is about half of `k × k`. Even the two largest sticks can't feed more than 92,681 seconds. That is a small loop.

### Why it is correct

One subtraction takes the same bits, from the same stick, as the single steps would. So the counts after each second agree with the first approach.

The loop may look at the fuller stick alone. If that one has too few bits, the other has no more, so neither can help.

### Two near misses

**Giving a tie to stick 2.** One wrong choice sends every later second to the opposite stick. The picture below makes this slip on the same example. The test `equal-sticks-trap` catches it too: the slip returns `[3, 1, 2]`, and the answer is `[3, 2, 1]`.

<figure data-figure="tie-slip"></figure>

**Stopping on an exact fit.** A stick with exactly `second` free bits can still pay, and it drops to 0. So the loop needs `>=`, not `>`. The test `one-bit-stick-one` catches this: with `>` the program crashes at second 1, one second too early.

### Cost

There is one step per second. The number of seconds grows with the square root of the free bits, so the time is O(sqrt(memory1 + memory2)). Only three numbers are kept, so the space is O(1).

Following a process step by step like this is called simulation. The saving comes from choosing a bigger step.
