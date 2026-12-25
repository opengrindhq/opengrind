You are given a strictly increasing list `arr` of positive integers. Keep some of its values, in their original order, and leave out any number of the others, even none.

The kept values form a Fibonacci-like chain when there are at least three of them, and each one after the first two is the sum of the two kept just before it.

Return the length of the longest Fibonacci-like chain you can keep. If there is none, return 0.

<figure data-figure="question"></figure>

## Constraints

- `3 <= arr.length <= 1000`
- `1 <= arr[i] < arr[i + 1] <= 10^9`
