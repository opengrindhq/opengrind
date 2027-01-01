## Factor every number in range

One number is easy to check. The trouble is the number of checks: 10,000 queries can each cover 10,000 numbers.

Start with one number. Try divisors from 2 up. The first one that divides it evenly is a prime, so count it. Then divide by it until it no longer goes in, so it can't be counted twice.

Stop when the divisor times itself is more than what is left. If what is left is more than 1, it is one last prime, so count it too. The picture below does this for 12.

<figure data-figure="divide-out"></figure>

That last prime is easy to miss. For 12, only 2 is ever divided out. Forget the 3 that is left and you get one prime, not two.

To answer a query, do this for every number in its range and count the matches. Now watch the orange boxes when two ranges overlap.

<figure data-figure="same-again"></figure>

Every count is right, but it is used once and lost. With `Q` queries, that is O(Q × (B − A) × √B) time. At full size it is about 100 million numbers to factor. The space is O(1) beside the answers.

## Count every number once, then walk each range

How many primes divide 6 has nothing to do with the query that asks. So find the count once for every number, and keep it.

There is a cheap way to do all of them together. Don't ask each number for its primes. Take each prime and add one to all of its multiples.

Nobody has to tell us which numbers are prime. Go up from 2. If a number's count is still 0, no smaller prime divides it, so it is a prime. In the picture below, blue marks the counts each prime adds to.

<figure data-figure="reach"></figure>

Each prime adds one to a multiple once, however many times it goes into it. That is why 8 ends with 1. Marking off multiples like this is called a sieve, after the Sieve of Eratosthenes.

Up to 10,000 this takes only 24,300 additions. In general it is O(M log log M), where `M` is the largest number. But each query still walks its range, so a wide range costs 10,000 lookups. The space is O(M).

## Sieve once, then prefix counts

The walk over a range can be done ahead of time too. Fix one `N` and go along the numbers from 1, keeping the total of matches so far. Write that total down at every number.

<figure data-figure="running-total"></figure>

Now each total answers a range that starts at 1. What about a range that starts at `A`? The matches from `A` to `B` are the matches up to `B`, without the ones up to `A - 1`. That is one subtraction. These totals are called prefix sums, or prefix counts here.

A query may ask for any `N` up to 10, so keep one row of totals for each. The picture below answers `A = 4`, `B = 7`, `N = 1`.

<figure data-figure="subtract"></figure>

### Why it is correct

Every match up to `B` is either below `A` or inside the range, never both. Taking away the ones below `A` leaves exactly the range.

Take away the total at `A - 1`, not at `A`. For the query `A = 7`, `B = 7`, `N = 1`, the total at 7 already counts 7. Using it gives 0, but 7 is prime, so the answer is 1. When `A` is 1, the total at 0 is 0, which is right.

### Cost

The sieve takes O(M log log M) time, with `M` = 10,000. Filling the totals takes 11 steps for each number, which is O(M). Each query is then two lookups, so `Q` queries add O(Q). The 11 rows of totals take O(M) space.
