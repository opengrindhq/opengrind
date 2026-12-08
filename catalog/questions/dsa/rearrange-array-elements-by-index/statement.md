You're given an array `arr` of `N` integers, where every value is between 0 and N-1.

Rearrange the array in place so that every `arr[i]` becomes the old value of `arr[arr[i]]`, for all positions. All positions change at once: each new value comes from the array as it was before the rearranging started.

Aim for `O(1)` extra space. The tests check only the final array, not how much space you use. Nothing is returned; the array itself is the answer.

## Constraints

- `1 <= N <= 10^4`
- `0 <= arr[i] <= N-1`
