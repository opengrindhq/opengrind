## Try every start for each piece

Let `ways[i]` be the number of lists that print the first `i` digits. The last number in such a list starts at some position `j` and ends at `i`. The digits before it can be printed in `ways[j]` ways, so `ways[i]` is the sum of `ways[j]` over every start `j` where `s[j:i]` is a valid number.

Trying every start for every end is correct. It does about 5 billion checks for 100,000 digits, so it is O(n²) time and O(n) space.

## Look back only as far as k has digits

The same sum works, but it only needs the starts close to the end. A number with more digits than `k` is bigger than `k`, so a piece can be at most as long as `k` has digits. That is at most 10 digits here. A piece that starts with `0` is never valid, so it is skipped too.

Each end checks at most 10 starts, so the time is O(n). The space is O(n) for the counts, and every sum is reduced modulo 10^9 + 7.

Take `s = "1234"` with `k = 100`. The pieces that fit are:

| End | Pieces that fit (start, ways) | Count |
|---|---|---|
| 1 | `1` (0, 1) | 1 |
| 2 | `2` (1, 1), `12` (0, 1) | 2 |
| 3 | `3` (2, 2), `23` (1, 1); `123` is over 100 | 3 |
| 4 | `4` (3, 3), `34` (2, 2); `234` is over 100 | 5 |

The answer is 5. It counts [1, 2, 3, 4], [12, 3, 4], [1, 23, 4], [1, 2, 34] and [12, 34].
