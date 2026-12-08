## Check every pair of positions

Take every two positions in the list. If their values differ by exactly `k`, the pair is good. Store each good pair as its two values, smaller first, in a set, so that repeats are dropped. The size of the set is the answer. This is correct, because it looks at every pair of positions.

It is also slow for the largest input. With 10,000 numbers there are about 50 million pairs of positions, and each one is checked. O(n²) time, and up to O(n²) space for the stored pairs.

## Count each value once

Count how many times each value appears. Then a pair is found by its smaller value: for a gap of `k` above zero, a value `x` makes a pair exactly when `x + k` is also in the list. Each value needs one look-up, and each pair is found once, from its smaller value.

Zero is the special case. A value is its own partner when `k` is zero, so the pair is only real when the value appears at least twice.

Take `[1, 9, 4, 6, 9]` with `k` of 3. The counts are 1, 4, 6 once each, and 9 twice. Check each value:

- 1: 1 + 3 = 4, which is in the list. One pair: (1, 4).
- 4: 4 + 3 = 7, not in the list.
- 6: 6 + 3 = 9, which is in the list. One pair: (6, 9).
- 9: 9 + 3 = 12, not in the list.

The answer is 2. The second 9 changes nothing, because each value is looked at once.

The steps are:

1. Count each value.
2. If `k` is zero, count the values that appear at least twice.
3. Otherwise, count each value whose value plus `k` is also counted.

The time is O(n), one pass to count and one pass over the distinct values. The space is O(n) for the counts.
