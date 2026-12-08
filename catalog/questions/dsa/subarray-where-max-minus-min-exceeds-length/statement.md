A list `arr` holds `N` integers, numbered from 1 to `N`.

Look for a run of neighbouring entries. A run qualifies when the gap between its biggest and smallest entry is larger than the number of entries it holds.

Return `[start, end]`, the first and last position of one qualifying run. Any qualifying run is accepted. If no run qualifies, return `[-1, -1]`.

## Constraints

- `2 <= N <= 10^6`
- `0 <= arr[i] <= 10^9`