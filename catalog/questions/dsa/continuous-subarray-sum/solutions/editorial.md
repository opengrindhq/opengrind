## Add up every run

Try each starting position. From there, add one value at a time, and at every step after the first, check whether the running sum is a multiple of k. The first hit answers yes; if none is found, the answer is no.

This is correct, and it is short. But with 100,000 values there are about five billion runs to try: O(n²) time, O(1) space.

## Match running remainders

Keep a running total, and store only its remainder when divided by k. Two positions with the same remainder mark a run whose sum is a multiple of k. The run is everything after the earlier position up to the later one.

Remember the earliest position where each remainder appeared, and start with remainder 0 at position -1, so that a run beginning at the first value is found too. At each new position, look up its remainder. If it is new, record it. If it was seen at least two positions earlier, the run in between has two or more values, so return true.

Take the first example, `nums = [5, 0, 0, 0]` with `k = 3`. The map starts as `{0: -1}`.

| Position | Value | Remainder | Action |
|---|---|---|---|
| 0 | 5 | 2 | new, record 2 at position 0 |
| 1 | 0 | 2 | seen at 0, but only one place back: skip |
| 2 | 0 | 2 | seen at 0, two places back: return true |

The run is positions 1 and 2, the two zeros. Their sum is 0.

Each value is looked at once, and each lookup is constant time. The total is O(n) time. The map holds at most min(n, k) remainders, so the space is O(min(n, k)).
