You are given an array of integers `arr`. A mountain is a run of neighboring values that rises to one peak and then falls:

- Every value before the peak is lower than the one after it.
- Every value after the peak is lower than the one before it.
- At least one value stands on each side of the peak, so a mountain has three values or more.

Two equal values side by side are neither a rise nor a fall, so no mountain contains both.

<figure data-figure="question"></figure>

Return the number of values in the longest mountain. If there is no mountain, return `0`.

## Constraints

- `1 <= arr.length <= 10,000`
- `0 <= arr[i] <= 10,000`
