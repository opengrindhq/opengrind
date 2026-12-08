You are given an array `arr` of `N` integers. Find the indices of its local minima and its local maxima.

An element `arr[i]` is a local minimum when it is strictly less than each of its neighbours. It is a local maximum when it is strictly greater than each of its neighbours. An element at either end has only one neighbour, so it is compared with that one only.

Return a 2-D list with two rows. The first row holds, in increasing order, the indices of all local minima. The second row holds, in increasing order, the indices of all local maxima. If a row would be empty, its only element is `-1`.

## Constraints

- `2 <= N <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
