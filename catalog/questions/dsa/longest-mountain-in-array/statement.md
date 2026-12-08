Call a contiguous piece of the array a mountain when all of these hold:

- It has at least three values.
- It rises strictly up to one peak, then falls strictly down to its last value.
- The peak is neither its first value nor its last value.

Given an array `arr`, return the length of its longest mountain piece. If the array has no mountain piece, return `0`.

## Constraints

- `1 <= len(arr) <= 10,000`
- `0 <= arr[i] <= 10,000`
