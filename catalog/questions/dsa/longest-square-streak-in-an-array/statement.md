You are given a list of integers, `nums`. A **square streak** is a group of at least two values picked from the list. Sorted from smallest to largest, each value after the first must be the square of the one before it.

The values of a streak can sit anywhere in the list, in any order. Return the number of values in the longest square streak. If there is none, return -1.

<figure data-figure="question"></figure>

The list can hold repeated values. A repeat never makes a streak longer, because no value here is its own square.

## Constraints

- `2 <= nums.length <= 10^5`
- `2 <= nums[i] <= 10^5`
