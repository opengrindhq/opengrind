## Simulate the moves until none fit

Each move needs a letter with a copy on its left and a copy on its right. It removes the nearest copy on each side and leaves the chosen letter in place. So a move removes two copies of one letter.

Simulate this directly: scan for any position that qualifies, delete the two copies, and start again until no position qualifies. The result is correct, because the number of copies of each letter that survive does not depend on the order of the moves. But the plain version checks every position against the whole string to find its nearest copies, which is O(n²) per move, and there can be a linear number of moves, so the total is O(n³) time with O(n) space for the string. That is far too slow for 200,000 letters.

## Count each letter and keep its parity

Look at one letter that appears `c` times. A move needs three copies: the chosen one, one on each side. Each move removes two copies, so the count drops by two while it is three or more. It stops at one copy if `c` is odd, and at two copies if `c` is even. No further move is possible from there.

Letters do not affect each other, because a move only touches copies of the letter it is built on. So the answer is the sum, over the letters, of 1 for an odd count and 2 for an even count. Counting takes one pass over the string: O(n) time, and O(1) extra space, since there are only 26 letters.

Walk-through on `s = "xxyxxxy"`. There are five `x`s and two `y`s. Five is odd, so the `x`s keep one copy. Two is even, so the `y`s keep two copies. The answer is 1 + 2 = 3.
