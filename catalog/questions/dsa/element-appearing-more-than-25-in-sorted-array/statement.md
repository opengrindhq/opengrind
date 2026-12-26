You are given an array of integers, sorted in non-decreasing order. Exactly one value fills more than a quarter of the places: its number of copies is larger than the length of the array divided by four. A value that fills exactly a quarter does not count.

Return that value.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10^4`
- `0 <= arr[i] <= 10^5`
- `arr` is sorted in non-decreasing order.
- Exactly one value occurs more than `arr.length / 4` times.
