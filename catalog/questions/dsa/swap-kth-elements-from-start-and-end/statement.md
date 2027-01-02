You are given an array `arr` of `N` integers and an integer `K`. Positions are counted from 1. The element `K` places from the start is at position `K`, and the element `K` places from the end is at position `N - K + 1`.

Swap those two elements, then return the whole array. Every other element stays where it is. If both are the same element, nothing changes.

<figure data-figure="question"></figure>

## Constraints

- `2 <= N <= 5000`, where `N` is the length of `arr`
- `1 <= K < N`
- Each value in `arr` is between `-10^9` and `10^9`
