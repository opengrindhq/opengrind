You are given a list `nums` of different positive integers and a positive integer `target`. Count the sequences of numbers from `nums` that add up to exactly `target`.

A number may be used any number of times in a sequence. Order matters: `1 + 2` and `2 + 1` are two different sequences.

Return the count, or `0` if no sequence adds up to `target`. The tests are chosen so that the count fits in a signed 32-bit integer.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 200`
- `1 <= nums[i] <= 1000`
- All the values in `nums` are different.
- `1 <= target <= 1000`
