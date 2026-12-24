You are given a list of integers `arr`. Return `true` if the whole list is a mountain, and `false` if it isn't.

The list is a mountain when all of these hold:

- It has at least three values.
- It rises to one peak: every value before the peak is lower than the value after it.
- Then it falls to the end: every value after the peak is lower than the value before it.
- The peak is not the first or the last value.

Two equal values side by side are neither a rise nor a fall, so a list that has them is not a mountain.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arr.length <= 10,000`
- `0 <= arr[i] <= 10,000`
