Write the positive integer `n` as a sum of powers of two, using as few of them as possible. There is only one way to do this. The powers of two are 1, 2, 4, 8 and so on.

List the powers you used from smallest to largest. This list is `powers`, and its indices start at 0.

You are also given `queries`. Each query is a pair `[left, right]`. Its answer is the product of the powers from index `left` to index `right`, with both ends included.

Return one answer per query, in the order of the queries. A product can be very large, so return each one modulo `10^9 + 7`.

<figure data-figure="question"></figure>

## Constraints

- `1 <= n <= 10^9`
- `1 <= queries.length <= 10^5`
- `0 <= left <= right < powers.length`
