## Add every position

For a query `[L, R]`, the value at position p is `nums[(p - 1) % n]`. Loop from L to R, add those values, and reduce the total. This is correct and easy to check by hand. But one range can cover a billion positions, and there can be many queries, so the work is the total length of all ranges: O(total length) time, O(1) extra space.

## Whole copies plus the leftover

Let `copy_sum` be the sum of one copy. Up to position x, the infinite array holds `x // n` whole copies, then the first `x % n` values of one more copy. So the sum from position 1 to x is `(x // n) * copy_sum` plus a running total over the first `x % n` values.

Build the running totals once, in O(n) time and space. A query `[L, R]` is the sum up to `R` minus the sum up to `L - 1`. Reduce that modulo `1000000007`, and add the modulus back if the result is negative. Each query is constant work, so the whole thing is O(n + q) time.

In fixed-width languages, reduce the copy count and the copy sum before multiplying, since the raw product can reach about `10^23`, far beyond 64 bits.

Walkthrough on the first example, `nums = [4, 1, 5]`: n is 3, copy_sum is 10, and the running totals are 0, 4, 5, 10. For the query [3, 7]:

- Up to 7: 7 // 3 = 2 whole copies, plus 1 leftover value. That is `2 * 10 + 4 = 24`.
- Up to 2: 0 whole copies, plus 2 leftover values. That is 5.
- `24 - 5 = 19`, which is the answer.
