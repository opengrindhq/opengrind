Given an array of integers `arr`, find the greatest value `x` in `arr` such that `x` equals the product of two elements of `arr` taken from different indices. The two elements may be equal in value, but they must sit at different indices, so 7 times 7 counts only if the value 7 appears twice. The value `x` itself may be one of the two elements, as long as the other element sits at a different index.

Return the greatest such `x`. If no value in `arr` qualifies, return `-1`.

## Constraints

- `2 <= arr.length <= 10^4`
- `1 <= arr[i] <= 10^5`
