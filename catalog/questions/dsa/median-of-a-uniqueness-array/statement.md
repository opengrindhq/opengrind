Take every subarray of `nums`. A subarray is one or more numbers that sit next to each other. For each one, count how many different values it holds: `[3, 1, 3]` holds two, 3 and 1.

Put all the counts in one list, sorted from smallest to largest. Return its median, the middle entry. When the list has two middle entries, return the smaller one.

The picture below shows the counts for the second example.

<figure data-figure="question"></figure>

Subarrays at different places count separately, even when they hold the same numbers.

## Constraints

- `1 <= nums.length <= 10^5`
- `1 <= nums[i] <= 10^5`
