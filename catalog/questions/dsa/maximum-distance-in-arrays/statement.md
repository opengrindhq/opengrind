You are given several lists of integers. Each list is sorted from smallest to largest, and no list is empty. Values may repeat.

Pick one value from one list and one value from a different list. Their distance is how far apart they are on the number line, so 3 and 8 have a distance of 5, and two equal values have a distance of 0.

<figure data-figure="question"></figure>

Return the largest distance you can make this way.

## Constraints

- `2 <= arrays.length <= 10^5`
- `1 <= arrays[i].length <= 500`
- `-10^4 <= arrays[i][j] <= 10^4`
- `arrays[i]` is sorted in ascending order
- There are at most `10^5` integers across all the lists
