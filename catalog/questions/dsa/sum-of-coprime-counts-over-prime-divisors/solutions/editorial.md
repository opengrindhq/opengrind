## Count every one

One sum is easy to work out by hand. The trouble is doing it for every `m` up to 100,000.

Start by following the definition. For each `m`, find its primes. For each prime `p`, set `x = m / p`, test every number from 1 to `x + 1`, and count the ones that share no factor above 1 with `x`. The test is the greatest common divisor, or GCD: it must be 1.

The picture below does this for `n = 6`. Watch the column for `x`: the same values keep coming back.

<figure data-figure="by-definition"></figure>

It is correct, because it is the definition. But for `n = 100,000` it makes about 2.3 billion GCD tests. That is O(n² log n) time, with O(n) space for the answer.

Two things are wasted. `c(1)` is counted again for every prime `m`. And each count tests its numbers one by one.

## Totient sieve

Fix both. Work out each count once, and work them all out together.

### One count without testing each number

A number shares a factor with `x` only if some prime of `x` divides it. So cross out the multiples of each prime of `x`, and count what is left. The picture below does it for `x = 12`.

<figure data-figure="prime-shares"></figure>

**Each prime `p` of `x` takes one in `p` of whatever still stands.** Earlier primes don't change that, because they cross out the same share of the multiples of `p` as of everything else.

The count of numbers from 1 to `x` that are left is called Euler's totient, written `phi(x)`. The number `x + 1` always counts as well. So `c(x) = phi(x) + 1`.

### Every count at once

The primes of one `x` take effort to find. Turn it around: take each prime, and visit its multiples. This is a sieve.

Start each `phi[x]` at `x`. When we reach `p` and `phi[p]` is still `p`, no smaller prime has touched it, so `p` is prime. It then takes its share from every multiple. The picture below shows the numbers behind each count. The code keeps only the column on the right.

<figure data-figure="every-count"></figure>

### Hand the counts out

Now build the sums the same way round. A prime `q` divides exactly the multiples `q`, `2q`, `3q` and so on. For each such `m`, add `c(m / q)` to `s(m)`.

<figure data-figure="hand-out"></figure>

Each pair of an `m` and one of its primes comes up exactly once. So 4 gets one addition, although 2 divides it twice, and 6 gets two.

### Where it goes wrong

- **Forgetting `x + 1`.** Adding `phi[x]` alone gives `[0, 1]` for `n = 2`. The answer is `[0, 2]`, as the test `two` checks.
- **Counting a prime every time it divides `m`.** 4 has the prime 2 once, though 2 divides it twice. The test `repeated-prime-trap` ends in 2, and this mistake ends in 4.
- **Handing out too early.** Adding to the sums inside the first loop reads `phi[3]` before 3 has taken its share. On `example-2` the last value comes out as 6. The answer is 5.
- **Taking the share from `x`.** With `phi[x] -= x / p`, 6 loses 3 and then 2, and ends at 1, not 2. It first shows at `n = 12`, the test `twelve`: the last value comes out as 5. The answer is 6.

### Cost

Each prime `p` visits `n / p` multiples in each pass. Added over all primes, that is O(n log log n) time, about 270,000 visits a pass for `n = 100,000`. The two lists take O(n) space.
