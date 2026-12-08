## Keep summing digits

Add up the digits of the number. If the total still has more than one digit, add up its digits again. Stop when a single digit is left.

Each round makes the number much smaller, so only a few rounds ever happen. The work depends on the number of digits: O(log num) time, with O(1) extra space.

Take 4096. Its digits add to 19. Then 1 + 9 makes 10, and 1 + 0 makes 1. The answer is 1.

## Read it from the remainder of nine

Look at what a round keeps. A power of ten leaves a remainder of 1 when divided by 9, so a number and the sum of its digits leave the same remainder. The final single digit is therefore that remainder.

Zero is the one exception, since it stays zero. For any positive number, the answer is the digit from 1 to 9 with the same remainder, which is `1 + (num - 1) % 9`. That takes O(1) time and O(1) space.

For 4096 the remainder when divided by 9 is 1, and the answer is 1, which matches the walk above.
