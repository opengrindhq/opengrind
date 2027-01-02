You get a list `nums` of distinct integers, a start value `start` and a goal value `goal`. Begin with `x = start`. In one step, pick any entry of `nums` and do one of these:

- add the entry to `x`,
- subtract the entry from `x`,
- replace `x` with `x` XOR the entry. XOR compares two numbers in binary and keeps the bits where they differ. For example, 1 XOR 3 is 2, because `01` and `11` differ only in the left bit.

You may use the same entry any number of times.

A step may only start from a value from 0 to 1000, inclusive. It may land on any integer. But once `x` is below 0 or above 1000, no further step is allowed.

Return the fewest steps that turn `start` into `goal`, or -1 if that is impossible. The goal may itself be below 0 or above 1000. The last step can still land on it.

<figure data-figure="question"></figure>

## Constraints

- `1 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`, and no two entries of `nums` are equal
- `0 <= start <= 1000`
- `-10^9 <= goal <= 10^9`
- `start != goal`
