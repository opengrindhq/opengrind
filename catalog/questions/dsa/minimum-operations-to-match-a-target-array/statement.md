You are given two lists of integers, `nums` and `target`, of the same length.

In one move, you pick a run of neighboring positions in `nums`. A run can be one position, several, or the whole list. Then you either add 1 to every entry in the run, or take 1 from every entry in it. A move can't do both. Entries may take any value along the way.

<figure data-figure="question"></figure>

Return the fewest moves that make `nums` equal to `target`. If they are already equal, return 0.

## Constraints

- `1 <= nums.length == target.length <= 10^5`
- `1 <= nums[i], target[i] <= 10^8`
