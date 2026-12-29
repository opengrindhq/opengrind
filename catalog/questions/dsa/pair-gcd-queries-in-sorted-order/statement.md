You get a list `nums` of positive integers and a list `queries` of positions. Numbers in `nums` can repeat.

Every two positions `i < j` in `nums` make a pair. Take the greatest common divisor (gcd) of the two numbers in each pair: the largest integer that divides both. Put these values in one list, sorted in ascending order. Equal values stay, so the list has one entry for every pair.

<figure data-figure="question"></figure>

For each query, find the value at that position of the sorted list. Positions start at `0`. Return the answers in the same order as the queries.

## Constraints

- `2 <= nums.length <= 10^5`
- `1 <= nums[i] <= 5 * 10^4`
- `1 <= queries.length <= 10^5`
- `0 <= queries[i] < nums.length * (nums.length - 1) / 2`
