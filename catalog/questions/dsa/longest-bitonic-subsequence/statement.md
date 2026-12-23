A subsequence is what remains after deleting some elements from an array, keeping the rest in their original order. Deleting none is allowed.

A sequence is bitonic when it rises strictly up to one top element, then falls strictly after it. Either part may be empty, so a sequence that only rises, only falls, or holds a single element is bitonic too. Two equal values next to each other are never a rise or a fall.

Given an array `arr` of integers, return the length of its longest bitonic subsequence.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 1000`
- `-10^6 <= arr[i] <= 10^6`
