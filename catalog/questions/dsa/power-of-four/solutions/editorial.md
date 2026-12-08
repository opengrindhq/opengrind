## Divide by four until it stops dividing evenly

Reject zero and negative numbers first. For a positive number, keep dividing by four while it divides evenly. A power of four reaches one this way. Any other factor leaves something behind that is not one.

Take 32. Dividing by four gives 8, and 8 divides by four again to 2. Two no longer divides evenly by four, and it is not one, so 32 is not a power of four.

The loop runs at most about 15 times for any input in range: O(log n) time, O(1) space. That is fast enough for a single number, but there is a shorter route.

## One set bit in an even position

Four is 100 in binary, and sixteen is 10000. Each has a single one-digit, and that digit sits at an even position when you count from the right, starting at zero. Thirty-two is 100000. Its one-digit sits at position five, which is odd, so it is not a power of four.

The test has three parts. The number must be positive. Subtracting one flips the lowest set bit off and turns on every bit below it, so `n & (n - 1)` is zero only when a single bit is set. Finally, `n & 0x55555555` keeps only the even-position bits, so it is non-zero only when that lone bit sits at an even position.

The check is a fixed handful of operations: O(1) time and O(1) space.
