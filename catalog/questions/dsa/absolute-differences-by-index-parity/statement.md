You are given a list `arr` of `N` non-negative integers. Index 0 is the first element, so the even positions are 0, 2, 4 and so on, and the odd positions are 1, 3, 5 and so on.

Handle the even positions first. Take those elements in order, and start a running value at the first one. For each later element x in that group, replace the running value with the absolute difference between the running value and x. The final running value is that group's result.

Do the same for the odd positions, separately from the even ones.

Return both results as a list: the even result first, then the odd result. A group with no elements gives 0.

## Constraints

- `1 <= N <= 50000`
- `0 <= arr[i] <= 100000`
