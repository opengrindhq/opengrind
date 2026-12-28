## Walk from A and count primes

A query asks for the K-th prime from `A` on, but primes follow no simple pattern. We can't jump to the K-th one. We have to find out which numbers are prime.

The simplest way starts at `A` and tests one number at a time. To test `x`, divide it by 2, 3 and so on, up to its square root. If `x` is above 1 and nothing divides it evenly, it is prime. A larger divisor needs no try, because it would pair with one below the square root.

The picture below walks the first example, from 4 to 20 with `K = 3`.

<figure data-figure="walk"></figure>

If the walk passes `B` first, the answer is -1.

This is correct but slow. One query can cover a million numbers, and each test can take up to 1,000 divisions. There can be 100,000 queries, and they test the same numbers again and again. With `Q` queries and a largest `B` of `M`, that is O(Q × M × √M) time. Besides the answers, the space is O(1).

## Count once, then search the counts

Whether 11 is prime doesn't depend on the query. So find every prime up to the largest `B` once, before answering anything.

Even that needs no divisions. Once we know 2 is prime, we know 4, 6, 8 and every later even number is not. Let each prime strike out its multiples.

<figure data-figure="strike-out"></figure>

This is the Sieve of Eratosthenes.

Next, add up as we go along. Let `count[x]` be how many primes there are from 1 to `x`. Counts kept this way are called prefix counts.

**The K-th prime from `A` on is where this count reaches `count[A - 1] + K`.** The first part is the primes before `A`, which the query must not use. So each query turns into one target number. The picture below works out the targets of three queries.

<figure data-figure="targets"></figure>

The last two queries have the same target, 7. The count reaches 7 at 17. That is in time for the second query, but past the end of the third.

Now we need the first `x` whose count reaches the target. The counts never go down, so one look at the middle rules out about half of them. This is binary search. The picture below runs it for the first query.

<figure data-figure="search"></figure>

### Why it's correct

Only a multiple of a smaller prime is struck out, so no prime is lost. A number that isn't prime has a prime factor no larger than its square root, and that prime strikes it out.

The search finds the first `x` in the whole table, not only from `A` to `B`. It still lands inside. The count at `A - 1` is below the target, because `K` is at least 1. So the answer is `A` or later. We checked that the count at `B` reaches the target, so the answer is at most `B`.

### Where it goes wrong

Take the count at `A - 1`, not at `A`. For the query `[2, 3, 2]`, the answer is 3. The count at 2 already holds the prime 2, so using it asks for one prime too many and returns -1.

Search for the target only after checking `B`. For `[2, 10, 5]` the count never reaches 5, and the search runs off the end.

Don't stop as soon as a middle count equals the target. In the picture, 12 has the count 5 too, but 11 is the first `x` that has it, so the search must go on.

### Cost

The sieve takes O(M log log M) time, close to a single pass, and the counts take one more pass. Each query is then one search of about 20 looks. The total is O(M log log M + Q log M) time. The two tables take O(M) space.
