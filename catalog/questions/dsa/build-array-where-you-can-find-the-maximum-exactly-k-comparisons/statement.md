Count the arrays that have exactly `n` elements, where every element is a whole number from 1 to `m`, and whose cost is exactly `k`.

The cost of an array comes from one left-to-right scan. Start with a running best of 0 and a cost of 0. An element larger than the running best becomes the new running best and adds 1 to the cost. An element that is not larger changes nothing.

Return the number of such arrays, modulo 10^9 + 7.

## Constraints

- `1 <= n <= 50`
- `1 <= m <= 100`
- `0 <= k <= n`
