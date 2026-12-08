## Try every block length

If the string is made of copies of a block, the block's length divides the string's length, and the string repeats every that many letters. So try each length from 1 up to half the string, skip the ones that don't divide the length, and check that every letter matches the letter one block earlier.

The check for one length scans the string, and only lengths that divide n get scanned. The worst case is O(n · d) time, where d is the number of divisors of n, with O(1) extra space. At 10,000 letters that is small, but it still rescans the string once per divisor.

## Longest border gives the period

A border of a string is a piece that is both a start and an end of it, shorter than the whole. Compute, for each prefix, the length of its longest border. One left-to-right pass does this, reusing earlier borders when a letter doesn't match.

If the whole string has a border of length b, the string repeats with period n − b. The string is a whole number of blocks exactly when that period divides n, and b is not zero.

Walkthrough on `abcab`, which is not a repeat:

| Index | Letter | Longest border of the prefix | Reason |
|---|---|---|---|
| 0 | a | 0 | one letter has no border |
| 1 | b | 0 | ab has no border |
| 2 | c | 0 | abc has no border |
| 3 | a | 1 | the prefix abca ends in a, which starts it |
| 4 | b | 2 | abcab ends in ab, which starts it |

The whole string has a border of 2, so the period is 5 − 2 = 3. Since 3 does not divide 5, the answer is false.

For `xyzxyz` the border is 3, the period is 3, and 3 divides 6, so the answer is true.

The pass is O(n) time and O(n) extra space.
