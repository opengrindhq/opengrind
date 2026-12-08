You are given several lists of integers. Each list is sorted from smallest to largest, and no list is empty.

Pick one value from one list and one value from a different list. The distance between two values is the gap between them on the number line, so the distance between 3 and 8 is 5. Return the largest distance you can make this way.

## Constraints

- `2 <= arrays.length <= 10^5`
- `1 <= arrays[i].length <= 500`
- `-10^4 <= arrays[i][j] <= 10^4`
- `arrays[i]` is sorted in ascending order
- There are at most `10^5` integers across all the lists
