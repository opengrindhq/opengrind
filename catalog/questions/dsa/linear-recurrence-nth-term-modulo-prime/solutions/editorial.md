## Step by step

Making the next term is easy. What makes this hard is how far away position `n` can be.

Start with the two ones and make one term at a time. Each new term needs only the last two, so those are all we keep. The picture below does this for `n = 6`.

<figure data-figure="walk"></figure>

Take the remainder at every step, so the numbers stay small. This is allowed because the rule only adds and multiplies, and both keep the final remainder the same.

The answer is right, but there is one step for every term. That is O(n) time and O(1) space. The test `max-n` asks for position one billion, which is too slow. We need to cover many steps at once.

## Double the step, and join the jumps you need

Every step does the same thing to the last two terms. So two steps together also do a fixed thing to them, and we can work it out once.

Write a step as a small table. Each row says how much of the newer and the older term to take. The picture below follows one step by another, and gets a table of the same form.

<figure data-figure="two-steps"></figure>

This sum, each row of one table with each column of the other, is matrix multiplication. It joins any two jumps into one. So a jump of two joined to itself is a jump of four, then eight, then sixteen.

From F(1) to F(n) is `n - 1` steps. Any such number is a sum of different jumps from 1, 2, 4, 8 and so on. Double the jump on every pass, and join only the ones in that sum.

The picture below reaches F(6), five steps away. Watch which tables go into the green one: the jump of one and the jump of four.

<figure data-figure="doubling"></figure>

At the end, the top row of the green table is used on F(1) and F(0). Both are 1, so the answer is the sum of that row. The code also doubles the jump once more on its last pass, and that table is never used.

This is called matrix exponentiation, done by repeated squaring.

### Why it's correct

Joining two tables gives exactly what one jump does after the other. All our tables are made of the same step, so the order of joining doesn't matter.

An odd number of jumps leaves one without a partner, and we take that one. The rest pair up into jumps twice as long. So no step is lost or taken twice, and the total is always `n - 1`.

### The traps

We start at F(1), not F(0). Joining `n` steps instead of `n - 1` lands one term too far. On `example-1` that returns 41, and the answer is 13.

Take the remainder after every joined sum, not only at the end. In C++ and Java, the numbers outgrow 64 bits by the test `fifty`. In Python they stay right, but grow so long that `max-n` is far too slow.

Each remainder can be just under 10^9 + 7. Even the sum in the step-by-step code, twice one term plus three times another, can pass 2^31 - 1. In a signed 32-bit integer it goes wrong on `wrap-trap`, where `n` is only 21. The C++ and Java code uses 64-bit integers, and the JavaScript tables use BigInt.

### Cost

The number of steps left is halved on every pass. For a billion, that is 30 passes. Each pass joins tables once or twice, and a join is eight multiplications. So this is O(log n) time. Only two small tables are kept, so it is O(1) space.
