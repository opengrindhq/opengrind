You get a list of whole numbers `arr`, indexed from 0. It is a **mountain**: the values climb to one highest value, the **peak**, and then fall. On the way up each value is strictly higher than the one before it. On the way down each is strictly lower.

Return the index of the peak.

<figure data-figure="question"></figure>

The peak is never the first or the last value. The input is always a mountain, so you don't need to check it.

Your solution must run in O(log n) time.

## Constraints

- `3 <= arr.length <= 10^5`
- `0 <= arr[i] <= 10^6`
