You are given two arrays of integers, `arr1` and `arr2`, of the same length.

For a pair of positions `i` and `j`, add three numbers: the gap between `arr1[i]` and `arr1[j]`, the gap between `arr2[i]` and `arr2[j]`, and the distance between `i` and `j`. Each gap is never negative, so it is the same whichever of the two values is larger. Positions are numbered from 0, and the two positions may be the same.

Return the largest total over all pairs of positions.

## Constraints

- `2 <= arr1.length == arr2.length <= 40000`
- `-10^6 <= arr1[i] <= 10^6`
- `-10^6 <= arr2[i] <= 10^6`
