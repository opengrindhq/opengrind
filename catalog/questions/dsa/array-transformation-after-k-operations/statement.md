Take a list `arr` with `N` integers, plus a count `K` that is zero or positive.

Each round, look up the biggest number currently in the list and call it `MX`. Every entry `x` then becomes `MX - x`, and all entries change together using that one `MX`. The next round starts from the list the previous round produced.

Run this round `K` times and hand back the final list. When `K` is 0, nothing runs and the list comes back as it was. Indices start at 0. Results can go past 32-bit range, so keep them in 64-bit integers.

## Constraints

- `1 <= N <= 10^4`
- `-10^9 <= arr[i] <= 10^9`
- `0 <= K <= 10^9`