## Link every pair that shares a factor

Two values can share nothing and still reach each other. In `[10, 21, 14]`, 10 and 21 have no common factor above 1. But 14 shares 2 with 10 and 7 with 21, so 10 reaches 21 through 14.

So testing every value against the first one is not enough. We have to follow links. Start at the first value and test it against all the others. Each value it links to is reached, and we test from that one next. When no reached value is left to test from, the walk ends.

The picture below walks this list. Watch how 21 is reached.

<figure data-figure="walk"></figure>

Links work both ways. If the first value reaches every other, any two values can reach each other through it.

### Cost

Each test finds a greatest common divisor (gcd), the largest factor two values share. 100,000 values make about 5 billion pairs. When few values link early, the walk tests a large part of them. With `n` values and `M` as the largest, that is O(n² log M) time. The marks for reached values take O(n) space.

## Join each value to its prime factors

**Two values share a factor above 1 exactly when they share a prime.** Any factor above 1 has a prime inside it, and that prime divides both values. So we never have to test a pair.

Make each prime a meeting place. Join every value to each of its primes, and values with the same prime meet there. In the picture below, watch what happens when 14 is joined to 7.

<figure data-figure="meet"></figure>

The code first fills a list with the smallest prime of every number up to `M`. This is a **sieve**: each prime marks its multiples that no smaller prime has marked. To get a value's primes, look up its smallest prime, divide it out fully, and repeat until 1 is left.

To store the groups, give every value and prime a **parent**, at first itself. Follow parents until they end, and you are at the **root**, which stands for the group. Joining two groups points one root at the other. This is called **union-find**.

<figure data-figure="roots"></figure>

At the end, find the root of every value. If they all match the first value's root, the answer is true. The next picture runs the second example, `[4, 9, 25, 2]`, where they don't.

<figure data-figure="cut-off"></figure>

### Why it's correct

Values that share a prime are both joined to it, so they get the same root. That covers every link. The other way round, two values meet at a prime only when both have it, so no join connects values that can't reach each other.

### Near misses

Joining each value only to its smallest prime loses links. The picture below shows that on `second-prime-link`, which is `[30, 77, 14]`. 14 has the prime 7 too, but that join is skipped. So 77 looks cut off, and this returns false where the answer is true.

<figure data-figure="smallest-only"></figure>

The value 1 has no primes, so it never joins anything. With two or more values, a 1 makes the answer false at once. Without that check, `ones-pair`, which is `[1, 1]`, goes wrong: both lead to root 1, so they look like one group. A single value is always true, even a 1, so test for that first.

### Cost

The sieve takes O(M log log M) time. No value up to 100,000 has more than six different primes, so there are few joins. While finding a root, the code points each number it passes at its grandparent. This **path halving** keeps later walks short, and the pictures leave it out.

Together that is about O(M log log M + n log M) time. The lists of smallest primes and parents take O(M) space.
