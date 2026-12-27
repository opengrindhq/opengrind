You are given `arrays`, a list of arrays of integers, and an integer `k`. Each array is sorted from smallest to largest. A value may repeat, in one array or across several.

Put all the values together in order, smallest first. Return the value in place `k`, counting from 1.

A value that appears twice takes two places. In 2, 2, 3, the second smallest value is 2.

<figure data-figure="question"></figure>

## Constraints

- `1 <= arrays.length <= 1000`
- `1 <= arrays[i].length`, so no array is empty
- The arrays hold `N` values in total, and `N <= 100000`
- `-10^9 <= arrays[i][j] <= 10^9`
- `1 <= k <= N`, so there is always an answer
