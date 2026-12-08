## Try every k for each query

For each query, compute the XOR of the array as it is at that moment, then try every `k` from 0 up to `2^maximumBit - 1`. Keep the `k` whose XOR with the array's XOR is largest. Then remove the last number and repeat. This is correct, because the answer is defined as the best `k`. But each query tries up to `2^maximumBit` values, and `maximumBit` can be 20. With 100,000 queries that is far too many steps. The time is O(n · 2^maximumBit) and the space is O(n) for the answers.

## Flip the running XOR and remove the last number

Let `v` be the XOR of the current array. The XOR of `v` and `k` is largest when every bit below `maximumBit` is 1, since `k` can set any of those bits and no higher bit is allowed. So the best `k` is `v` XOR `(2^maximumBit - 1)`.

Start with the XOR of the whole array. Answer the first query with that formula. To get the next query's XOR, XOR out the last number, since the array just lost it. Repeat from the end of the array toward the front. Each query costs one step, so the time is O(n), and the space is O(n) for the answers.

On the first example, `nums = [1, 2, 5]` with `maximumBit = 3`, the mask is `7`:

| Query | Array | XOR of array | Answer (XOR with 7) |
|---|---|---|---|
| 1 | 1, 2, 5 | 6 | 6 XOR 7 = 1 |
| 2 | 1, 2 | 3 | 3 XOR 7 = 4 |
| 3 | 1 | 1 | 1 XOR 7 = 6 |

The answers are `[1, 4, 6]`.
