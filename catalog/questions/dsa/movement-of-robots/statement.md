Some robots stand on an infinite number line. Robot `i` starts at position `nums[i]`. When the command is given, every robot starts walking and moves one unit each second. The string `s` gives the direction of each robot: `R` means it moves toward larger numbers, and `L` means it moves toward smaller numbers.

When two robots occupy the same place, they both turn around at once and keep walking in their new directions. Two robots can meet halfway between two whole positions, such as at 1.5; they turn around there with no time lost.

After `d` seconds, find the sum of the distances between every pair of robots. Each pair of robots counts once. Return the sum modulo `10^9 + 7`.

## Constraints

- `2 <= nums.length <= 10^5`
- `-2 * 10^9 <= nums[i] <= 2 * 10^9`
- `0 <= d <= 10^9`
- `nums.length == s.length`
- `s` consists only of the letters `L` and `R`.
- All values in `nums` are distinct.
