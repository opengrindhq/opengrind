You are given a list `arr` of `N` non-negative integers. Positions count from 0. Positions 0, 2, 4 and so on are even, and positions 1, 3, 5 and so on are odd.

The elements at even positions form one group, and the elements at odd positions form another. Work out one result for each group:

- Take the group's elements in order, and start a running value at the first one.
- For each later element x of that group, replace the running value with the absolute difference between the running value and x.
- The last running value is the group's result. A group with no elements gives 0.

Return both results as a list: the even result first, then the odd result.

<figure data-figure="question"></figure>

## Constraints

- `1 <= N <= 50000`
- `0 <= arr[i] <= 100000`
