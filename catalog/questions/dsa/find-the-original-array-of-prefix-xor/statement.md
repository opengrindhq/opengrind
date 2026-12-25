An array of integers `arr` is hidden. You are given its running XOR, a list `pref` of the same length. Each value `pref[i]` is `arr[0] ^ arr[1] ^ ... ^ arr[i]`, the XOR of every element from the start up to position `i`.

Here `^` is bitwise XOR: each bit of the result is `1` where the two bits differ, and `0` where they are the same.

<figure data-figure="question"></figure>

Return `arr`. Exactly one array fits any given `pref`.

## Constraints

- `1 <= pref.length <= 10^5`
- `0 <= pref[i] <= 10^6`
