You get `nums`, a list of integers. Its numbers are read in pairs: positions 0 and 1, then 2 and 3, then 4 and 5, and so on. The list is beautiful when both of these hold:

- Its length is even.
- The two numbers in each pair are different.

An empty list is beautiful too.

<figure data-figure="question"></figure>

You may delete any numbers. The rest keep their order and close up the gaps, so every number after a deleted one moves one place to the left. The pairs are read from the list that is left.

Return the fewest deletions that make the list beautiful.

## Constraints

- `1 <= nums.length <= 10^5`
- `0 <= nums[i] <= 10^5`
