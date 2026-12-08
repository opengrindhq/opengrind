## Add up each window

For every index that has `k` values on each side, add up its `2k + 1` values and divide by `2k + 1`, rounding down. Every other index gets `-1`.

This is correct and simple. But neighbouring windows share almost all their values, and this adds them all up again for every index. Each window costs O(k), and there are about n windows, so the time is O(n × k). When k is about a quarter of a list of 100,000, that is about 2.5 billion additions. Space is O(1) beyond the output.

## Slide a running total

Neighbouring windows differ by one value at each end. The window centred one step to the right gains the value just past its right end and loses the value at its left end. So keep one running total, and update it with two steps per index.

Start with the first full window, the one centred at index `k`, and sum its values once. Then, for each later centre, add `nums[centre + k]` and subtract `nums[centre - k - 1]`. Divide the total by `2k + 1` at every centre.

Take `nums = [2, 4, 6, 8, 10]` and `k = 1`. The first full window is centred at index 1: 2 + 4 + 6 = 12, so its average is 4. The running total then changes like this:

| Centre | Add | Remove | Total | Average |
|---|---|---|---|---|
| 1 | | | 12 | 4 |
| 2 | 8 | 2 | 18 | 6 |
| 3 | 10 | 4 | 24 | 8 |

Indices 0 and 4 have no full window, so they stay -1.

This is O(n) time, since each index costs one addition and one subtraction, and O(1) space beyond the output. Totals can pass 2^31 on large windows, so the running total needs a 64-bit integer in C++ and Java.
