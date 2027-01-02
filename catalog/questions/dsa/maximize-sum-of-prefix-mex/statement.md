You are given an array `arr` of `N` non-negative integers. Values may repeat.

The MEX of a list is the smallest non-negative integer missing from it. For example, the MEX of `[0, 1, 4]` is 2, and the MEX of `[3]` is 0.

You may put the array in any order. Prefix `i` is the first `i` elements of that order, for every `i` from 1 to `N`. Add up the MEX of all `N` prefixes.

<figure data-figure="question"></figure>

Return the largest sum any order can give.

## Constraints

- `1 <= N <= 10^5`
- `0 <= arr[i] <= 10^9`
