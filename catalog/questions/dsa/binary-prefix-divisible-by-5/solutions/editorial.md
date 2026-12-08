## Rebuild each prefix as a number

For each position, take the bits from the start up to that position, read them as a binary number, and check whether that number is divisible by 5. This is correct, and it is simple to write.

It is slow for long arrays. A prefix of 100,000 bits is a number with 100,000 bits, and building it again for every position costs about n² work, with n up to 100,000. Most of that work repeats what was done for the previous prefix.

## Keep only the remainder

The value of a prefix is what matters, but only its remainder when divided by 5 decides the answer. Appending a bit doubles the value and adds the bit. That is the same as: the new remainder is `(2 × old remainder + bit) mod 5`. The remainder is always 0 to 4, so the number is never kept in full.

Start with remainder 0, the empty prefix. Update the remainder for each bit, and record `true` when it is 0.

This is O(n) time, with O(1) extra space beyond the answer.

## Walk through an example

Take `nums = [1, 0, 1, 0]`.

| Bit | Remainder before | New remainder | Divisible by 5? |
|---|---|---|---|
| 1 | 0 | (0 × 2 + 1) mod 5 = 1 | no |
| 0 | 1 | (1 × 2 + 0) mod 5 = 2 | no |
| 1 | 2 | (2 × 2 + 1) mod 5 = 0 | yes |
| 0 | 0 | (0 × 2 + 0) mod 5 = 0 | yes |

The answer is `[false, false, true, true]`. The prefixes spell 1, 10, 101 and 1010, and the last two are 5 and 10.
