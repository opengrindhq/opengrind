Some robots stand on an endless number line, each at a different position. Robot `i` starts at `nums[i]`. The positions may come in any order.

All robots start walking at the same moment, one unit per second. The letter `s[i]` gives robot `i`'s direction: `R` is towards larger numbers and `L` is towards smaller ones.

When two robots meet, both turn around at once and keep walking. They can meet halfway between two whole positions, such as at 1.5.

<figure data-figure="question"></figure>

After `d` seconds, add up the distances between every pair of robots, counting each pair once. Return the sum modulo `10^9 + 7`.

## Constraints

- `2 <= nums.length <= 10^5`
- `-2 * 10^9 <= nums[i] <= 2 * 10^9`
- `0 <= d <= 10^9`
- `nums.length == s.length`
- `s` consists only of the letters `L` and `R`.
- All values in `nums` are distinct.
