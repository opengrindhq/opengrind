## Pattern

Greedy, left to right: make each number end as low as it can. Binary search on a list of primes, built once by the Sieve of Eratosthenes, finds what to subtract.

## Key insight

The next number only has to end above this one. So the lower this one ends, the more values the next one may take, and the lowest end never loses a choice. To end lowest, subtract the largest prime below `x - prev`, where `prev` is the end before it.

## Questions that lead there

1. Show `question`. The third number is smaller than the second. What could we do about it?
2. A number near 1000 has over a hundred primes to choose from. What happens if we try every choice for every number?
3. When we reach the second number, what do we need to know about the first?
4. Show `room` one part at a time. Before each bar, ask where the 13 ends and whether 3 can end above it. Is there any value a red bar covers that the green one misses?
5. So which end do we want for each number?
6. Show `scan` one part at a time. Why is 11 crossed out, when 12 − 11 is still positive? Why can we stop at 7?
7. Which primes leave more than `prev`? Write it as one comparison.
8. Show `walk` one part at a time. Let the learner fill the next column before you show it.
9. What if no prime is small enough? Show `none-fits` and stop before the third number. Is the answer false already?
10. The scan looks at 165 primes to find 7. The list is sorted. What does one look at the middle tell us?
11. Show `halves` one part at a time. After each look, which primes are still possible?

## Traps

- **Leaving a number alone because the list climbs so far.** Ask what 11 can do after a 13 that was kept. Let them run `decreasing-fixable`.
- **Subtracting the smallest prime that fits.** Ask where 13 ends, and whether 3 can end above that. Let them run `counterexample-smallest-prime`.
- **Returning false as soon as no prime fits.** Ask whether the number is already above the end before it. Let them run `all-equal-three`, where no prime fits the last 5, yet it is already above 3.
- **Accepting a prime equal to `x - prev`.** Ask where the number would end. Let them run `example-1`: 7 − 7 leaves 0, which isn't above the starting 0.

## Prerequisites

- What a prime is, and how a sieve strikes out multiples.
- Binary search in a sorted list, for the last value below a bound.
- A greedy choice, and how swapping one choice for a better one proves it safe.
