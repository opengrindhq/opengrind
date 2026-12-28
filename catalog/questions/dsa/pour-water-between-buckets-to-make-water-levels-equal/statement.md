You have a row of buckets. Bucket `i` holds `buckets[i]` units of water.

You can pour any amount of water, fractions included, from one bucket into another, as many times as you like. Every pour loses `loss` percent of the water poured. If you pour out `x` units, only `x × (100 - loss) / 100` units arrive.

<figure data-figure="question"></figure>

You want every bucket to end with the same amount of water. Return the largest amount that is possible. It can be a fraction, and an answer within 0.00001 of the true value is accepted.

## Constraints

- `1 <= buckets.length <= 10^5`
- `0 <= buckets[i] <= 10^4`
- `0 <= loss <= 99`
- Every `buckets[i]` and `loss` is an integer.
