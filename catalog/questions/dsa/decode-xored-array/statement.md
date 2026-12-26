An array of non-negative integers `arr` is hidden. You are given `encoded`, made from its neighbours: each value `encoded[i]` is `arr[i] ^ arr[i + 1]`. You are also given `first`, which is `arr[0]`.

Here `^` is bitwise XOR: each bit (binary digit) of the result is `1` where the two bits differ, and `0` where they are the same.

<figure data-figure="question"></figure>

Return `arr`. It has one more element than `encoded`, and exactly one array fits any input.

## Constraints

- `1 <= encoded.length <= 9999`
- `0 <= encoded[i] <= 10^5`
- `0 <= first <= 10^5`
