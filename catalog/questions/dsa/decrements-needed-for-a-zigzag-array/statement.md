You are given an array of integers `nums`. One move picks an element and lowers it by 1. Elements may go below zero.

An array is zigzag when at least one of these holds:

- every element at an even index is strictly greater than the elements right next to it
- every element at an odd index is strictly greater than the elements right next to it

The first and last elements have only one element next to them. An array with a single element is already zigzag.

Return the fewest moves that make `nums` zigzag.

The picture below draws the fourth example.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
