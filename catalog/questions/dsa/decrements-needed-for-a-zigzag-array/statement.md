A move picks one element and lowers it by 1. Elements may become negative.

An array is zigzag when its elements alternate up and down. More exactly, it is zigzag when either every element at an even index is strictly greater than its neighbours, or every element at an odd index is strictly greater than its neighbours. A neighbour is the element directly before or after it in the array. An element with no neighbours, such as the only element of a one-element array, counts as greater than all of them, so such an array is already zigzag.

Return the fewest moves needed to turn `nums` into a zigzag array.

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 1000`
