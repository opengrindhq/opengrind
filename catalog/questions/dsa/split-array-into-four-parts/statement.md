You are given an array of integers `nums`. Split it into four parts, in order.

Let `size` be the length of `nums` divided by four, rounded down. The first three parts each hold exactly `size` elements, taken from the front of the array in order. The fourth part holds all the remaining elements, so it can be longer than the others.

Return the four parts as a list of four lists. A part with no elements is an empty list.

## Constraints

- `0 <= nums.length <= 10^5`
- `-10^9 <= nums[i] <= 10^9`
