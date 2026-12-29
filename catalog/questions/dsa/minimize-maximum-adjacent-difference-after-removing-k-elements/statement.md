You get a list `values`, sorted from smallest to largest, and a number `k`. Remove exactly `k` values from the list, from anywhere in it. The values that stay keep their order.

<figure data-figure="question"></figure>

Now take the difference between each two neighbours that are left. Return the smallest possible value of the largest of those differences.

- Values may repeat, and two equal neighbours have a difference of 0.
- At least two values always stay, so there is always an answer.

## Constraints

- `3 <= values.length <= 1000`
- `1 <= values[i] <= 10^6`
- `values` is sorted in non-decreasing order
- `0 <= k <= values.length - 2`
