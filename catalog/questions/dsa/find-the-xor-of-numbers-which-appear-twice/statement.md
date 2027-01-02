Each value in the list `nums` appears either once or twice. The two copies of a value can be anywhere in the list.

Return the XOR of the values that appear twice, using each of those values one time. If no value appears twice, return 0.

XOR, written `^`, compares two numbers bit by bit. A bit of the result is 1 where the two bits differ, and 0 where they are the same. For example, `7 ^ 6` is `111 ^ 110` in binary, which gives `001`, or 1.

<figure data-figure="question"></figure>

If exactly one value appears twice, the answer is that value.

## Constraints

- `1 <= nums.length <= 50`
- `1 <= nums[i] <= 50`
- Each value in `nums` appears once or twice.
