## Walk left to right, trying primes one by one

Every number has many primes it could lose, and each choice limits the numbers after it.

The brute force tries every choice for every number. A number near 1000 has over a hundred primes to choose from. Each new number multiplies the count of combinations, so even a short list takes far too long.

But the numbers after this one care about only one thing: where this number ends. The picture below tries three ends for the 13 in `[13, 3]`. Watch where each bar starts.

<figure data-figure="room"></figure>

The lower a number ends, the more values the next one may take. So go left to right and make each number end as low as it can, still above the one before.

Which prime does that? The next picture takes 12, when the number before it has ended at 2.

<figure data-figure="scan"></figure>

If `prev` is the end before it, the prime must be below `x - prev`. The largest such prime gives the lowest end. Here is the whole first example.

<figure data-figure="walk"></figure>

Sometimes no prime is below `x - prev`. Then keep the number, and check whether it is above `prev` as it stands. Four 4s show both outcomes.

<figure data-figure="none-fits"></figure>

### Why it's correct

Take any choice of primes that works. Swap its first end for the lowest one possible. The second number was above the old end, so it is above the new one too. Do the same for the second number, then the third, up to the last. The list still climbs. So if any choice works, ours does.

### Where it goes wrong

- **Leaving a number alone because the list climbs so far.** On `[13, 11]` this keeps 13, and 11 can never pass it. Ending 13 at 2 works.
- **Subtracting the smallest prime that fits.** On `[13, 3]` this ends 13 at 11, too high for 3.

### Cost

We need the primes up to M = 1000, the largest value. Build them once: go up from 2, and let each prime strike out its multiples. This is the Sieve of Eratosthenes. It takes O(M log log M) time and O(M) space.

Each of the n numbers may then scan the whole list. The walk takes O(n × M) time at most.

## The same walk, searching primes by halves

The scan forgets that the list is sorted. If one prime is too large, so is every prime after it. If one is small enough, every prime before it is a worse choice. So one look in the middle rules out about half of the list.

This is binary search. The picture below looks for the same prime as before, in a short list.

<figure data-figure="halves"></figure>

In Python, `bisect_left(primes, target)` counts the primes below `target`, which is `x - prev`. The prime we want is the last of those. If the count is 0, no prime fits.

### Why it's correct

Both approaches subtract the same prime from every number. Only the way to find it differs.

### Where it goes wrong

The prime must be strictly below `x - prev`. If it is equal, the number ends exactly at `prev`, and the list doesn't climb. In the first example, an equal prime would take 7 down to 0, which isn't above the starting 0. The code would return `false`, and the right answer is `true`.

### Cost

There are 168 primes up to 1000, so a search takes at most 8 looks instead of 168. The walk is O(n log M) time. Building the primes adds O(M log log M), and the list takes O(M) space.

With only 1,000 numbers of at most 1000, the scan is fast enough too. The gain grows with the largest value.
