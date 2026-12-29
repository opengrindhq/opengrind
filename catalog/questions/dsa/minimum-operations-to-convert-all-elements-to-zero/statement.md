You have a row of integers `nums`. None is negative, and values can repeat.

One operation picks any subarray, a run of neighbouring elements. It finds the smallest value in that subarray and sets every copy of it there to 0. Nothing else changes. If the subarray holds a 0, its smallest value is already 0, so the operation changes nothing.

The picture shows one operation on the first three numbers of `[3, 1, 2, 1]`.

<figure data-figure="question"></figure>

Return the fewest operations that make every element 0. If every element is already 0, return 0.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
