## Try every first number

X can be huge, and the sequences have no fixed length. Listing them all is hopeless, so we need to count them in groups.

Start with the first number. Say X is 12 and the first number is 2. What is left is 6, and the rest of the sequence must multiply to 6. That is the same question on a smaller number.

Whatever is left always divides X. So count the sequences for every divisor of X, from small to large. For one divisor, add up the counts of everything its first number can leave. The number 1 gets a count of 1, for the empty sequence that ends every list.

The picture below does this for the second example, where X is 12. Watch the blue boxes: they are what the first number can leave.

<figure data-figure="first-number"></figure>

Every sequence has exactly one first number, so each is counted once. This way of building answers from smaller ones is dynamic programming.

The trouble is the number of divisors. An exponent of 99 gives a prime 100 choices, so `nums = [99, 99]` has 10,000 divisors and four such exponents have 100 million. With D divisors the time is O(D² × N), because every pair is compared. The space is O(D × N), to hold the exponents of every divisor.

## Count by length, then remove the ones

The primes don't care about each other. Where the 3s go says nothing about where the 2s go. So fix the length of the sequence, and share out one prime at a time.

To share two 2s between two numbers, put them in a row with one divider. The 2s before the divider go to the first number, and the rest go to the second.

<figure data-figure="dividers"></figure>

In general, `a` copies shared between `m` numbers need `m - 1` dividers. That makes `a + m - 1` spots, and we choose which ones hold dividers. The count is C(a + m - 1, m - 1), a method called stars and bars. Here C(n, r) is the number of ways to choose r things from n.

Each prime is shared on its own, so the counts multiply.

<figure data-figure="slots"></figure>

There is a catch. A number that gets no primes is a 1, and the question doesn't allow 1s.

<figure data-figure="pairs"></figure>

### Removing the ones

Let `ways[m]` count the sequences of `m` numbers, 1s allowed. For length `k`, pick one place and set it to 1. The other places can be filled in `ways[k - 1]` ways. Do this for each place and take those away.

That takes away too much. A sequence with two 1s goes twice, once for each 1. So add back the sequences for each pair of places, then take away each three, and so on. The picture below follows each kind of sequence of three numbers.

<figure data-figure="signs"></figure>

Only the sequences with no 1 stay counted. This is called inclusion-exclusion. The picture below runs it on the second example, one length at a time.

<figure data-figure="remove-ones"></figure>

### Why it's correct

A sequence with `t` ones, for any `t` above 0, is added and taken away equally often. Its total is C(t, 0) - C(t, 1) + C(t, 2) - ..., which is always 0. A sequence with no 1 is counted once.

The length must run up to the sum of `nums`. Each number above 1 uses at least one prime, so no sequence is longer. Stopping at the largest exponent returns 1 on the first example, but the answer is 3.

One more trap is the size of the factorials. The top of C(a + m - 1, m - 1) is an exponent plus a length, not an exponent alone. For `nums = [99, 99]` it reaches 296.

### Cost

Let S be the sum of `nums`. Factorials and their inverses are worked out once, so each C(n, r) takes constant time. Filling `ways` takes S × N steps, and removing the ones takes about S² / 2. The time is O(S × N + S²), and the space is O(S).
