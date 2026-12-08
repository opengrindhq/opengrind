## Adjust set bits from num1

Initialize `x = num1` and count its set bits. Let `target` be the number of set bits in `num2`.

If `x` has more set bits than `target`, we must clear the surplus 1s. Clearing the lowest set bits first (using `x &= x - 1`) preserves the highest set bits of `num1`, which cancels the largest powers of two in the XOR result.

If `x` has fewer set bits than `target`, we need additional 1s. Turning on the lowest unset bits first ensures that the extra 1s added to the XOR result are as small as possible. This approach takes O(log(num1 + num2)) time and O(1) space.

## Greedy bit placement

We can construct `x` from 0 in two greedy passes:

1. **Cancel the highest bits first:** Iterate from bit 31 down to 0. If `num1` has bit `i` set and we still have set bits available (`target > 0`), set bit `i` in `x` and decrement `target`. Because higher bit positions carry greater weight, neutralizing these bits minimizes the resulting XOR value most aggressively.
2. **Fill leftover quota at the lowest positions:** If `target > 0` after examining all bits of `num1`, we must place the remaining set bits where `num1` has 0s. Iterate from bit 0 up to 31, setting any bit not yet set in `x` until `target` reaches 0. Placing them at the lowest available positions incurs the smallest possible numerical penalty.

In the first example, `num1 = 25` (binary 11001) and `num2 = 7` (binary 111 with 3 set bits):
- Target set bits = 3.
- In Pass 1, bits 4, 3, and 0 are set in `num1`. Examining from MSB down:
  - Bit 4 is set: set bit 4 in `x` (x = 16), target = 2.
  - Bit 3 is set: set bit 3 in `x` (x = 24), target = 1.
  - Bit 0 is set: set bit 0 in `x` (x = 25), target = 0.
- Pass 2 is skipped since `target = 0`.
- The result is `x = 25`, achieving `25 ^ 25 = 0`.

Both passes iterate over 32 bit positions, taking O(1) time and O(1) auxiliary space.
