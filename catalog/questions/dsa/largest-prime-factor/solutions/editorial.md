## Try every number from n down

We want the largest prime that divides `n`. Checking one number is easy, but there can be a billion of them to check.

The simplest way is to walk down from `n`. The first number that divides `n` and is prime is the answer, because everything larger has already failed. If the walk gets down to 1, no prime divides `n`, and the answer is -1.

The picture below walks down from 60. Each step stops at a number that divides 60, tinted orange. A smaller number that divides it is tinted blue, and rules it out.

<figure data-figure="walk-down"></figure>

The answer is 5, so the walk passes 55 numbers first. On `n = 1000000000` the answer is also 5, and the walk takes almost a billion steps. That is O(n) time and O(1) space, which is too slow.

## Divide out factors up to the square root

Work up from 2 instead. When a number `d` divides `n`, divide `n` by it and keep the smaller number. That takes one copy of `d` out and leaves every other prime where it was.

Two things shrink the search. The primes still to find all divide what is left, so none can be larger than it. And once `d` no longer divides what is left, no multiple of `d` does either.

The picture below runs this on 60. Watch how few numbers survive each step. The walk down took 55 numbers to reach 5; here three divisions leave nothing else.

<figure data-figure="shrink"></figure>

### Why it can stop early

The loop stops when `d × d` is more than what is left. Every factor below `d` is already out. If the leftover split into two factors, both would be at least `d`, and their product would be too big.

So a leftover above 1 is prime. It is also larger than every prime taken out, so it is the answer. Trying divisors in order up to this point is called trial division.

Every `d` that divides is prime too. If it had a smaller factor, that factor would have been taken out before.

### When nothing is left

Sometimes the last division leaves 1. Then the answer is the last prime taken out, so the code remembers it in `largest`. The picture below shows this on 98.

<figure data-figure="leaves-one"></figure>

At `d = 7`, 49 is left, and 7 × 7 is exactly 49. The loop must still run, so its test is `d * d <= n`, not `<`.

For `n = 1` the loop never runs and nothing is above 1. `largest` keeps its starting value, -1.

### The trap

Don't forget the leftover. On `n = 14`, dividing by 2 leaves 7, and 3 × 3 is more than 7, so the loop ends. Returning the last `d` that worked gives 2. The answer is 7.

### Cost

The loop never tries a `d` above the square root of `n`, which is about 31,600 for a billion. Each division at least halves what is left, so there are at most 29 of them. That is O(√n) time. Only `d`, `largest` and what is left are stored, so it is O(1) space.
