You are given an array `arr` of `N` integers. Count the non-empty subsequences in which all elements are equal.

<figure data-figure="question"></figure>

A subsequence is made by deleting some elements, possibly none, and keeping the rest in their original order. Two subsequences are different when they use different positions, even if they hold the same values. A subsequence of one element always counts.

Return the count modulo `10^9 + 7`.

## Constraints

- `1 <= N <= 10^5`
- `0 <= arr[i] <= 10^9`
