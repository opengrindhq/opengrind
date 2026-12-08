## Scan each character

A binary string uses only the characters 0 and 1. So the check is: look at every character, and if one of them is anything else, the answer is false. If every character passes, the answer is true.

Nothing else about the string matters. A leading zero is allowed, and so is a string made only of zeros. The length does not change the rule.

Stop early. As soon as one character breaks the rule, return false. The rest of the string never needs a look.

On the first example, `bits = '101101'`:

| Position | Character | Is 0 or 1? |
|---|---|---|
| 0 | 1 | yes |
| 1 | 0 | yes |
| 2 | 1 | yes |
| 3 | 1 | yes |
| 4 | 0 | yes |
| 5 | 1 | yes |

Every character passes, so the answer is true. On `'10201'`, position 2 holds a 2, so the scan stops there and returns false.

The scan reads each character once: O(n) time for a string of length n. It stores nothing beyond its position, so the space is O(1).
