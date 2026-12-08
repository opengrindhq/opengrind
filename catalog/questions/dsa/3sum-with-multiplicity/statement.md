You get an array `arr` of integers and a number `target`. Count the triples of indices `i < j < k` whose values add up to the target, so that `arr[i] + arr[j] + arr[k] == target`.

Two triples are different when their indices differ, even if their values are the same.

The count can grow large, so return it modulo 1000000007 (that is, 10^9 + 7).

## Constraints

- `3 <= arr.length <= 3000`
- `0 <= arr[i] <= 100`
- `0 <= target <= 300`
