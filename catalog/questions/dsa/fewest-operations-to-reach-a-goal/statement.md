You get a list `nums` of distinct integers, a starting value `start` and a goal value `goal`. Begin with `x = start`. You may repeat any of these steps, using any entry of `nums` each time:

- add the entry to `x`,
- subtract the entry from `x`,
- XOR `x` with the entry. XOR is the bitwise exclusive-or of two integers.

A step may only start from a value between 0 and 1000, inclusive. A step may land on any integer, even one below 0 or above 1000. But once a step lands outside that range, no further step can start from it.

Return the fewest steps that turn `start` into `goal`, or -1 if that is impossible. The goal itself may lie outside the range 0 to 1000. It is then reached by a step that starts inside the range.

## Constraints

- `1 <= nums.length <= 1000`
- `-10^9 <= nums[i] <= 10^9`, and no two entries of `nums` are equal
- `0 <= start <= 1000`
- `-10^9 <= goal <= 10^9`
- `start != goal`
