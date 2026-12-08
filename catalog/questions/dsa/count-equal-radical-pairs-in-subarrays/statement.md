You get an array `a` of positive integers and a list of queries. Each query asks about one contiguous part of the array, given by a 0-based left index and a right index, both included.

Two positions `i` and `j` with `i < j` form a twin pair when `a[i]` and `a[j]` have exactly the same set of prime factors. For example, 2 and 4 both have only the prime 2, so they are a twin pair. 6 and 12 both have the primes 2 and 3, so they are a twin pair too. 2 and 6 are not, because 6 also has the prime 3. The number 1 has no prime factors, so it forms a twin pair only with another 1.

For each query, count the twin pairs whose two positions both lie inside that part of the array. Return the counts as a list, in the same order as the queries.

## Constraints

- `1 <= a.length <= 30000`
- `1 <= a[i] <= 10000`
- `1 <= left.length = right.length <= 30000`
- `0 <= left[k] <= right[k] < a.length`
