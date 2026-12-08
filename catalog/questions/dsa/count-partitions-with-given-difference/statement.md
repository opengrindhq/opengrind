You are given a list `arr` of non-negative integers and a non-negative difference `diff`. Choose a group S1 of positions in `arr`. The other positions form group S2, so every position is in exactly one of the two groups.

Count the choices of S1 for which the sum of S1 minus the sum of S2 equals `diff`. Each choice counts separately, so equal values at different positions give different choices. Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= len(arr) <= 200`
- `0 <= diff <= 10^4`
- `0 <= arr[i] <= 50`
