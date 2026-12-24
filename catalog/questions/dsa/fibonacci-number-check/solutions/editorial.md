## Walk the sequence

We are given a number, not its place in the sequence. So we don't know which term to compare it with.

But the terms never get smaller. Start at 0 and 1, and keep adding the last two to get the next. Stop at the first term that reaches or passes `n`. If that term equals `n`, the answer is true. If it is larger, `n` was jumped over, and no later term can come back to it.

The picture below looks for 10. Watch the crossed-out numbers: they lie between two terms, so they can't be terms themselves.

<figure data-figure="walk"></figure>

For `n = 8` the same walk lands on 8 and returns true. The walk must start at 0, not 1, or it says false for `n = 0`.

### Cost

From the third term on, the terms at least double every two steps. So the walk takes O(log n) time: 21 steps for `n = 10000`. It keeps two numbers, so it uses O(1) space.

## Test the formula

Can we tell from `n` alone, with no terms at all? We can, because a term and its two neighbours fit together in a fixed way.

Multiply the term before by the term after. The product always misses the term's own square by exactly 1. Around 3 it is 2 × 5 = 10, against 9. Around 5 it is 3 × 8 = 24, against 25. Around 8 it is 5 × 13 = 65, against 64. One step up the sequence keeps the size of the gap and flips its sign.

Now build a square from those pieces. The picture below does it for 3, whose neighbours are 2 and 5.

<figure data-figure="wrap"></figure>

Each strip holds `n × n` boxes, give or take one. So the whole square holds `5 × n × n`, plus or minus 4. That is the test: **`n` is a Fibonacci number exactly when `5n² + 4` or `5n² - 4` is a perfect square**, a whole number times itself.

To test a value, take its square root rounded down and multiply that root by itself. If the value comes back, it is a perfect square. The picture below tests 13, which passes on the second try.

<figure data-figure="test-thirteen"></figure>

Both signs matter, because the gap flips from term to term. Checking only the plus value gives false for 13. For 8 the plus value already hits: 324 is 18 × 18.

A number outside the sequence misses twice, as 10 does here.

<figure data-figure="test-ten"></figure>

### Why no other number passes

Suppose `5n² + 4` or `5n² - 4` is a square, for some `n` above 0. Take its root, subtract `n` and halve. That gives a whole number `p`, no larger than `n`, and it acts as the term before `n`.

Now walk backwards: from the pair `p, n` to the pair `n - p, p`, and so on. The numbers shrink, and the gap of 1 survives every step. So the walk can only end at 0 and 1, where the sequence starts. Walking forward again reaches `n`, so `n` is a term.

The number 0 passes too: its plus value is 4, which is 2 × 2. Its minus value is below zero, which the code turns away before taking a root.

### Cost

There are two values to test, each with one square root and a few multiplications. That is O(1) time and O(1) space.

A decimal square root can be off by a little when the value is very large. So the C++, Java and JavaScript code moves the root up or down until its square fits. Python has an exact whole-number square root.
