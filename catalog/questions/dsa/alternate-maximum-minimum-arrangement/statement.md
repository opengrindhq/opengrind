You get a list of positive integers, `arr`, sorted from smallest to largest. Values can repeat.

Return a new list with the same values in a different order. Fill it from left to right. The first place takes the largest value, the second takes the smallest, the third takes the second largest, the fourth takes the second smallest, and so on until every value is placed.

<figure data-figure="question"></figure>

Each value must appear in the new list as many times as it does in `arr`.

Aim for O(n) time.

## Constraints

- `1 <= arr.length <= 10^5`
- `1 <= arr[i] <= 10^9`
- `arr` is sorted from smallest to largest.
