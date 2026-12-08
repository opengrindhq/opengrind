You hold two strings `s` and `t`, both of length `n`. A move cuts `l` letters off the end of `s`, for some `l` from 1 to `n - 1`, and places that piece in front of the letters that remain. For example, in `pqrst` the last two letters can be moved to the front, which gives `stpqr`.

Given `k`, count the move sequences of length exactly `k` that change `s` into `t`. Two sequences are different when they cut a different length at some step, even if the strings along the way are the same.

Report the count modulo `10^9 + 7`.

## Constraints

- `2 <= n <= 5 * 10^5`, where `n` is the length of both `s` and `t`
- `1 <= k <= 10^15`
- `s` and `t` contain only lowercase English letters
