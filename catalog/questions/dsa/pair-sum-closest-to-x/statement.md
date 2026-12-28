You are given `arr`, a list of integers sorted from smallest to largest, and an integer `x`. Values in `arr` can repeat and can be negative.

Choose two different positions in `arr` and add the values there. The pair's gap is how far that sum is from `x`, above or below: the absolute difference between the sum and `x`. Find the pair with the smallest gap.

Return its two values as a list, the smaller one first. Two equal values from different positions are a valid pair. If several pairs have the same smallest gap, return any one of them.

<figure data-figure="question"></figure>

## Constraints

- `2 <= len(arr) <= 10^5`
- `-10^6 <= arr[i] <= 10^6`
- `arr` is sorted in non-decreasing order
- `-2 * 10^6 <= x <= 2 * 10^6`
