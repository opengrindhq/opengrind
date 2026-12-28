You have two strings `s` and `t`, both of length `n`. One move cuts the last `l` letters off `s`, for any `l` from 1 to `n - 1`, and puts that piece in front of the rest. For example, moving the last two letters of `pqrst` gives `stpqr`. The next move works on the new string.

<figure data-figure="question"></figure>

Given `k`, count the sequences of exactly `k` moves that turn `s` into `t`. Two sequences are different when some move in them takes a different number of letters, even if the strings along the way are the same.

Return the count modulo `10^9 + 7`. It is 0 when no sequence works.

## Constraints

- `2 <= n <= 5 * 10^5`, where `n` is the length of both `s` and `t`
- `1 <= k <= 10^15`
- `s` and `t` contain only lowercase English letters
