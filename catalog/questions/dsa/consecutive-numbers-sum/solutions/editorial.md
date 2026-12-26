## Try every starting number

It is easy to check one run of numbers. The hard part is knowing you have found them all.

A run has exactly one starting number. So try every start from 1 to `n`, and add the next numbers until the sum reaches `n`. The picture below walks the second example.

<figure data-figure="trying-starts"></figure>

This never misses a run, because every run begins at one of the starts we try. But for `n` near a billion there are a billion starts, and small starts add thousands of numbers each. Together that takes O(n log n) time, which is far too slow. It keeps a few counters, so O(1) space.

## Count the ways from the primes of n

Can we count the runs without looking for them? Draw one run as rows of squares, then fit an upside-down copy against it.

<figure data-figure="run-rows"></figure>

So every run gives `length × (first + last) = 2n`. We call two numbers that multiply to `2n` a split. One side of a run's split is odd and the other is even.

The next picture goes the other way, from splits back to runs. Watch which rows survive, and which number in them turns green.

<figure data-figure="splits"></figure>

Runs and odd divisors match one to one. Each run has one odd side, which divides `n`. Each odd divisor of `n` fixes one split, and that split gives one run. So the answer is the number of odd divisors of `n`.

### Counting them fast

An odd divisor is made of the odd primes of `n`. So take every 2 out first, then count the choices for each prime that is left. The exponent is how many times a prime comes out.

<figure data-figure="take-primes"></figure>

With several primes, the choices multiply. The search tries `p = 3, 5, 7` and so on while `p × p` is at most what is left of `n`. If more than 1 is left at the end, that is one last prime, and it doubles the count.

<figure data-figure="choices"></figure>

When `n` is a power of two, such as 4, only 1 is left after the 2s. The count stays 1: only `n` on its own.

### Where it goes wrong

**Counting even divisors too.** Every divisor of `n` seems to be worth a run. The picture below tests that on 18.

<figure data-figure="evens-too"></figure>

The test `billion` catches it: a billion has 100 divisors, but only 10 of them are odd.

**Stopping the length too early.** Another good way is to try each length and check whether a run of that length fits. But a run can be longer than the square root of `n`.

<figure data-figure="three-lengths"></figure>

A run of `k` numbers adds up to at least `1 + 2 + … + k`, which is `k × (k + 1) / 2`. So the lengths must go on while that sum is at most `n`. The test `twenty-one` catches the early stop.

### Cost

The search stops once `p × p` passes what is left of `n`, so `p` never goes above the square root of `n`. That is O(√n) time. For `n` near a billion it means at most about 16,000 odd numbers, not a billion starts. It keeps a few numbers, so O(1) space.
