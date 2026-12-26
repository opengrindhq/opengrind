You get two lists of integers, `arr1` and `arr2`. Return `true` if every value in `arr2` can be matched with its own copy of that value in `arr1`. Otherwise return `false`.

Values can repeat, and each copy in `arr1` can be matched only once. So if `arr2` has a value three times, `arr1` must have it at least three times.

<figure data-figure="question"></figure>

The order of the values doesn't matter, and values left over in `arr1` are fine.

## Constraints

- `1 <= len(arr1) <= 10^5`
- `1 <= len(arr2) <= 10^5`
- `0 <= arr1[i] <= 10^9`
- `0 <= arr2[i] <= 10^9`
