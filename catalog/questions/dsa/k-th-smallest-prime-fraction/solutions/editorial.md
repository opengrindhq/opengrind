## Sort every fraction

Write down every fraction `arr[i] / arr[j]` with `i < j`. With `n` values there are `n(n - 1) / 2` of them. Sort the list by value and return the one at position `k`. This is correct and simple. For 1,000 values it means about half a million fractions to build and sort, so it costs O(n² log n) time and O(n²) space. It still finishes within the limit at this size, but it does far more work than the answer needs.

## Search on the value

Instead of listing fractions, guess a value `x` and count how many fractions are at most `x`. The count never drops as `x` grows. So the `k`-th smallest fraction is the point where the count first reaches `k`, and a binary search over `x` finds it.

To count fractions at most `x` quickly, take each numerator in turn. For `arr[i]`, the fraction `arr[i] / arr[j]` gets smaller as `j` grows. Keep a pointer `j` that moves right until the fraction is at most `x`. Every later denominator also works, so that adds `n - j` to the count. The pointer for the next numerator never has to move left, so one pass counts everything.

Take `arr = [1, 3, 7]` and `k = 2`. The fractions in order are 1/7 ≈ 0.143, 1/3 ≈ 0.333 and 3/7 ≈ 0.429.

| Guess `x` | Fractions at most `x` | Move |
|---|---|---|
| 0.5 | 3 | high = 0.5 |
| 0.25 | 1 | low = 0.25 |
| 0.375 | 2 | high = 0.375 |
| 0.3125 | 1 | low = 0.3125 |
| 0.34375 | 2 | high = 0.34375 |

The range keeps shrinking around 0.333. Once it is tight, the largest fraction at most `x` is 1/3, so the answer is `[1, 3]`.

With a fixed number of rounds, the time is O(n) per round, and the space is O(1).
