You get a list of queries. Each query is a pair `[left, right]`. For each query, count the whole numbers `n` with `left <= n <= right` that meet both rules:

- `n` is a prime number.
- Every digit of `n` is a prime digit, meaning 2, 3, 5 or 7.

For example, 73 qualifies: it is prime, and both of its digits, 7 and 3, are prime digits. 79 does not: it is prime, but its digit 9 is not a prime digit.

<figure data-figure="question"></figure>

Return one count for each query, in the same order as the queries. Both ends of each range count.

## Constraints

- `1 <= len(queries) <= 100`
- `1 <= left <= right <= 8000` for every query
