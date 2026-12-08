You have a list `arr1` and another list `arr2`, plus a non-negative number `d`. A pair takes one value `a` from `arr1` and one value `b` from `arr2`, and it is valid when `b` is at least `a` and at most `a + d`. Each element (each position in either list) can be in at most one pair. Equal values at different positions count as separate elements. Report how many valid pairs you can build.

## Constraints

- `1 <= arr1.length <= 10^5`
- `1 <= arr2.length <= 10^5`
- `-10^9 <= arr1[i] <= 10^9` and `-10^9 <= arr2[j] <= 10^9`
- `0 <= d <= 10^9`
