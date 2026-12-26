## Add every pair

The rule is easy to follow by hand. What makes it slow is the number of pairs.

The simplest way takes each pair in turn, works out its gcd and adds it. Euclid's method finds a gcd: keep replacing the larger number by the remainder until nothing is left. The picture below does this for the numbers up to 5.

<figure data-figure="every-pair"></figure>

It is correct, since no pair is missed. But at `n = 5000` there are about 12.5 million pairs. Each gcd takes up to about log n divisions, so the time is O(n² log n). The space is O(1).

## Group pairs by their gcd

There are millions of pairs, but at most `n` different gcds. If we knew how many pairs have gcd `d`, we could add `d` times that number in one go.

### Count one group

Look at the pairs with gcd 2, up to 10. The next picture halves both numbers of each one.

<figure data-figure="divide-out"></figure>

The same works for any `d`. Dividing by `d` turns a pair with gcd `d` into a pair with gcd 1, up to `n // d`, which is `n / d` rounded down. Multiplying takes it back. So we only ever count pairs with gcd 1, up to different limits.

### Count the pairs with gcd 1

Fix the larger number `b`. Call a smaller number that has gcd 1 with it a partner of `b`. How many partners does 10 have?

<figure data-figure="partners"></figure>

This count is Euler's totient function, written phi. We need it for every number up to `n`, so we don't factor each one. A sieve lets each prime cut all its multiples in one walk. Watch how a number that is not prime gives itself away.

<figure data-figure="sieve"></figure>

Each pair has one larger number. So adding up the partner counts gives the pairs with gcd 1 up to every limit. These running totals are called prefix sums.

<figure data-figure="prefix-sums"></figure>

### Add the groups

Now each gcd needs one lookup. Watch how few pairs are left once `d` passes 1.

<figure data-figure="groups"></figure>

### Why it's correct

Every pair has exactly one gcd, so it falls in exactly one group. Dividing by `d` matches that group one to one with the pairs counted in `prefix[n // d]`. So each pair adds its own gcd, once.

### Where it goes wrong

**Counting every pair of multiples.** A pair such as 2 and 4 is two multiples of 1 and also two multiples of 2. Added for both, it counts twice. The picture below shows this on the test `six`.

<figure data-figure="count-multiples"></figure>

**Starting the running total at 1.** `phi[1]` is 1, but the number 1 has no smaller number to pair with. For `n = 1` that start gives 1, and the answer is 0. Returning 1 for every `n` up to 2 gives the same wrong answer.

### Cost

A prime `p` cuts `n / p` numbers. Over all primes that adds up to O(n log log n), which is close to one pass. The running totals and the groups take one pass each. The two lists use O(n) space.

At `n = 5000` that is roughly 30,000 small steps in place of 12.5 million gcds.
