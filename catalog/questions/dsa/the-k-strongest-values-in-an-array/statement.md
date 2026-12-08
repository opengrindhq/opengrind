You are given a list of integers, `arr`, and an integer `k`.

Find the centre of the list. Sort a copy of the list and take the value at position `(n - 1) // 2` (the first position is 0), where `n` is the length and `//` rounds down. The centre is always one of the values in the list, and for a list of even length it is the lower of the two middle values.

Every value has a distance from the centre, which is how far it is from the centre ignoring direction. A value is stronger than another when its distance is larger. If two values are the same distance from the centre, the bigger value is the stronger one.

Return the `k` strongest values in `arr`. The answer may be given in any order. A value that appears several times in `arr` can be returned as many times as it appears.

## Constraints

- `1 <= arr.length <= 10^5`
- `-10^5 <= arr[i] <= 10^5`
- `1 <= k <= arr.length`
