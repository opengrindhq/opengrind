You are given a list `nums`, where every number is a power of two (1, 2, 4, 8 and so on), and a positive integer `target`.

In one operation, pick a number greater than 1 in the list, remove it, and add two copies of half its value to the end of the list. You may repeat this on any number in the list, including the new ones.

Return the fewest operations needed so that some of the numbers in the list, each used at most once, add up to exactly `target`. The chosen numbers don't have to be next to each other. Return `0` if the list can already do it, and `-1` if no number of operations can.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `1 <= nums[i] <= 2^30`
- `nums[i]` is a power of two, and values may repeat
- `1 <= target < 2^31`
