You are given a list of integers `nums`. A pivot is an element with every element to its left strictly smaller than it, and every element to its right strictly greater than it. The first or last element can be a pivot when one of its sides is empty.

Return the value of the pivot. If more than one element is a pivot, return the one that comes first. If there is no pivot, return -1. Every value in `nums` is at least 0, so -1 can never be a pivot value.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^9`
