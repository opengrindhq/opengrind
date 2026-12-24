You are given a list `nums` of integers, sorted from smallest to largest. Values may repeat, and may be negative.

<figure data-figure="question"></figure>

Split the list into one or more runs. A run is made of numbers from the list, each exactly one more than the number before it. The numbers of a run don't have to sit next to each other in the list.

- Every number in the list belongs to exactly one run.
- Every run has at least three numbers.

Return `true` if the list can be split this way, and `false` if it can't.

## Constraints

- `1 <= nums.length <= 10^4`
- `-1000 <= nums[i] <= 1000`
- `nums` is sorted from smallest to largest.
