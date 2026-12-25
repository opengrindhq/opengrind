## Walk the range

Making the next Fibonacci number takes one addition. What makes the question hard is how far along the range can be.

The simplest way is to make every number from `fib(0)` up. Add the ones from position `n` through `m`. The picture below does this for `n = 3` and `m = 5`.

<figure data-figure="walk"></figure>

The answer is right, but there is one step for each position up to `m`. That is O(m) time and O(1) space. The test `full-range` needs a billion steps, which is too slow.

## Take one running total from another

A running total is the sum of everything from position 0 up to some position. Write the running totals under the numbers, and compare each with the number two places on.

<figure data-figure="one-less"></figure>

The total is always one less. It starts that way, and every step adds the same number to both sides. So the total up to position `k` is `fib(k+2) - 1`, with no adding up.

The range is the total up to `m`, without the total of what comes before `n`.

<figure data-figure="subtract"></figure>

The two minus ones cancel, and the answer is `fib(m+2) - fib(n+1)`. When `n` is 0, nothing comes before it, and `fib(1) - 1` is 0, as it should be.

### Reach a far number quickly

Now we need just two numbers, but walking to `fib(m+2)` is still slow. Two neighbours let us jump. Call them `a` and `b`, at some position and the next.

<figure data-figure="from-a-pair"></figure>

The first orange number, `a × (b - a) + b × a`, is the same as `a × (2 × b - a)`. The code uses that shorter form.

So each jump doubles the position. Any position can be built this way from its bits, read from the left: double for every bit, then move one place on if the bit is 1. The code gets `fib(m+2)` as the neighbour of position `m + 1`, and `fib(n+1)` as the neighbour of position `n`.

<figure data-figure="double"></figure>

This is called fast doubling. A billion has 30 bits, so 30 jumps replace a billion steps.

### The traps

Stopping at the total up to `m` keeps the numbers before `n`. On `start-two-trap` that returns 7, and the answer is 6.

Subtracting `fib(n)` takes away too little. On `example-1` it returns 11, not 10.

Only remainders after dividing by 1000000007 are kept, so the first can be smaller than the second. In C++, Java and JavaScript the result is then negative. Add 1000000007 to fix it. The test `max-single` catches this.

A product of two remainders needs about 60 bits. Cut to 32 bits, it goes wrong on `wrap-small`, where `m` is only 50. The C++ and Java code uses 64-bit integers, and the JavaScript code uses BigInt.

### Cost

The Python code makes one jump for each bit of `m + 1` and of `n`, at most 30 each. The other languages always read 32 bits, and the leading zeros change nothing. A jump is a few multiplications, so this is O(log m) time. Only the pair is kept, so it is O(1) space.
