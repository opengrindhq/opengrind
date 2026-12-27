You are given a list `arr` of zeros and ones. Cut it into three parts, each holding at least one element, so that all three read as the same binary number.

A part is read from its first element to its last, as one binary number. So `110` reads as six. Zeros in front of a part do not change its value, so `0011` and `11` read the same.

<figure data-figure="question"></figure>

Describe the cuts with two positions `i` and `j`, where `i + 1 < j`:

- The first part is `arr[0]` through `arr[i]`.
- The second part is `arr[i + 1]` through `arr[j - 1]`.
- The third part is `arr[j]` through the last element.

Return `[i, j]` for any pair of cuts that works. If none does, return `[-1, -1]`.

## Constraints

- `3 <= arr.length <= 3 * 10^4`
- Each `arr[i]` is `0` or `1`.
