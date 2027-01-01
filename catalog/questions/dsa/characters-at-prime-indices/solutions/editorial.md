## Test each index on its own

The characters are easy to collect. The work is in knowing which indices are prime, because no simple formula lists the primes.

The plain way is to test each index `i` on its own. Divide it by 2, then 3, and so on. If one of them divides `i` evenly, `i` is not prime.

We can stop at the square root of `i`. If `i` splits into two factors, the smaller one is at most the root. So an index with no divisor up to there has none at all.

The picture below tests the twelve indices of "ambidextrous". Watch the "÷ 2" row: every index from 4 on starts with the same division.

<figure data-figure="one-by-one"></figure>

It is correct, because every index gets a full test. Indices 0 and 1 are never tested, so they are never kept.

One test takes up to about √n divisions, so this is O(n × √n) time. For 10,000 characters it makes about 118,000 divisions, which is fast enough here. But the work grows quickly, and every test forgets what the earlier ones found.

## Sieve the indices, then keep the prime ones

Once we know that 2 is prime, we know that 4, 6, 8 and every later even index is not. We can strike them all out without one division.

So turn the question round. Don't ask each index for its divisors. Let each prime strike out its multiples, then read off the characters that are left.

Keep one flag for each index. All start as prime, except 0 and 1. Walk up from 2. If an index is still standing, it is prime, so strike out its multiples.

The picture below runs this on the same word. Watch what 3 has left to strike, and how little happens after it.

<figure data-figure="strike-out"></figure>

This is called the Sieve of Eratosthenes. A last pass over the text keeps each character whose flag still says prime.

### Why it's correct

Only a multiple of a smaller prime is ever struck out, so no prime index is lost. And every index above 1 that isn't prime has a smaller prime factor. That prime strikes it out before the walk gets there.

Why can a prime `i` start at `i × i`? A smaller multiple, such as 2 × 3 for 3, has a smaller prime factor. An earlier prime has already struck it.

### Where it goes wrong

**Stopping one index early.** The last index needs its strike too. On the text "0123456789", index 9 is 3 × 3. A loop that ends before it keeps the 9 and returns "23579", but the answer is "2357".

**Starting the flags at 1.** No prime divides 1, so nothing ever strikes it out. On the text "ab" that mistake returns "b", but the answer is an empty string.

### Cost

A prime `p` strikes out at most `n / p` indices. Added up over all the primes, that is O(n log log n) time. The log of a log grows so slowly that this is close to a single pass. For 10,000 characters it makes about 17,000 strikes.

The flags take O(n) space. That is the price for never dividing.
