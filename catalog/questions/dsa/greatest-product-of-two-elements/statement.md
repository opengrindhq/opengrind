You are given an array of integers `arr`. Find the greatest value `x` in `arr` that equals the product of two elements of `arr` at different indices.

<figure data-figure="question"></figure>

- The two elements may have equal values. So 49 counts as 7 times 7 only if the value 7 appears at least twice.
- `x` itself may be one of the two elements. In `[1, 7]`, 7 is 1 times 7, so the answer is 7.

Return the greatest such `x`. If no value in `arr` qualifies, return `-1`.

## Constraints

- `2 <= arr.length <= 10^4`
- `1 <= arr[i] <= 10^5`
