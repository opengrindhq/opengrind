Someone took a list of integers called `original` and added the double of every number in it. Then they shuffled the result. The longer list is `changed`.

<figure data-figure="question"></figure>

Given `changed`, return the numbers of `original`, in any order. A number can appear more than once, and each copy in `original` adds its own double.

If no list `original` could have made `changed`, return an empty list.

## Constraints

- `1 <= changed.length <= 10^5`
- `0 <= changed[i] <= 10^5`
