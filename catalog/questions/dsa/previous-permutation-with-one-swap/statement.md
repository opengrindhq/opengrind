You are given a list of positive integers, `arr`. Swap the values at two positions, once. Return the largest list you can reach this way that is still smaller than `arr`.

<figure data-figure="question"></figure>

Compare two lists from left to right, as words are ordered in a dictionary: the first place where they differ decides.

Values may repeat. Swapping two equal values leaves the list the same, not smaller.

If no swap makes the list smaller, return `arr` unchanged.

## Constraints

- `1 <= arr.length <= 10^4`
- `1 <= arr[i] <= 10^4`
