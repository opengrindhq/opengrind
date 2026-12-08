## Read one character at a time

A number in any base is built the same way. Start with a total of 0. For each character from left to right, multiply the total by the base and add the character's value. The characters 0 to 9 are worth 0 to 9, and A to F are worth 10 to 15.

Walking through 1A3 in base 16:

| Character | Value | Below the base? | Total |
|---|---|---|---|
| 1 | 1 | yes | 0 x 16 + 1 = 1 |
| A | 10 | yes | 1 x 16 + 10 = 26 |
| 3 | 3 | yes | 26 x 16 + 3 = 419 |

The answer is 419.

## Check each character

A character is only usable when its value is below the base. In base 8, 9 can't appear. In base 10, F can't appear, and in base 2 the digit 2 can't appear. If any character fails this check, the whole string is invalid, so return -1 at once.

## Why the total fits

For a string that can be read, the value is at most 1,000,000,000, and every running total is the value of a prefix of the string, which is never bigger than the full value. So every total fits in a 32-bit integer. In C++ and Java the code still uses a 64-bit type, which costs nothing here.

## Complexity

Each character is handled once: O(n) time for a string of length n, and O(1) space for the total.
