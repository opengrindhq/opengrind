You are given an array `arr` of `N` integers. Find the indices of its local minima and its local maxima.

- An index is a **local minimum** when its value is strictly lower than the value of every neighbour it has.
- An index is a **local maximum** when its value is strictly higher than the value of every neighbour it has.

The neighbours of an index are the positions just before and just after it. The first and last indices have only one neighbour each. Values may repeat, and an index whose value equals a neighbour's is neither a minimum nor a maximum.

<figure data-figure="question"></figure>

Return a list of two rows. The first row holds the indices of all local minima, and the second holds the indices of all local maxima. Indices start at 0, and each row is in increasing order. A row with no indices holds only `-1`.

## Constraints

- `2 <= N <= 10^5`
- `-10^9 <= arr[i] <= 10^9`
