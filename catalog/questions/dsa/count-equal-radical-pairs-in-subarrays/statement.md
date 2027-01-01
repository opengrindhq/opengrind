You get a list `a` of positive integers and a list of ranges. Range `k` covers the positions from `left[k]` to `right[k]`, both included. Positions count from 0.

Two positions `i < j` form a **twin pair** when `a[i]` and `a[j]` have exactly the same set of prime factors. How many times a prime divides the value does not matter.

- 2 and 4 are twins: both have only the prime 2.
- 6 and 12 are twins: both have the primes 2 and 3.
- 2 and 6 are not: 6 also has the prime 3.
- 1 has no prime factors, so its only twin is another 1.

<figure data-figure="question"></figure>

For each range, count the twin pairs with both positions inside it. Return the counts in the order of the ranges. Values and ranges may repeat.

## Constraints

- `1 <= a.length <= 30000`
- `1 <= a[i] <= 10000`
- `1 <= left.length = right.length <= 30000`
- `0 <= left[k] <= right[k] < a.length`
