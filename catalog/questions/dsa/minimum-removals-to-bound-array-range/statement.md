You are given an array `arr` of `n` integers and an integer `k`.

The range of a set of values is its largest value minus its smallest. Remove as few elements as you can so that the range of the elements left is at most `k`. A range of exactly `k` is allowed.

Return the number of elements you removed.

<figure data-figure="question"></figure>

Values may repeat and may be in any order. The elements you keep need not be side by side in `arr`. A single element has a range of 0, so there is always a valid answer.

## Constraints

- `1 <= n <= 10^5`, where `n` is the length of `arr`
- `-10^9 <= arr[i] <= 10^9`
- `0 <= k <= 10^9`
