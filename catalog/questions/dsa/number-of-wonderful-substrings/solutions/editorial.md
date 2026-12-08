## Check every substring

For each starting letter, extend the substring one letter at a time. Keep a set of flags, one per letter, that is on when that letter has appeared an odd number of times so far. Each time the substring is extended, count it if at most one flag is on. Clearing the lowest set bit and checking for zero tells you that.

This is correct. But there are about n²/2 substrings, so with 100,000 letters it is far too slow: O(n²) time, O(1) space.

## Count pairs of running flags

The flags of a substring are the difference between two running flag sets: the set after its end, and the set just before its start. Taking the difference of two flag sets is the XOR of their bits, so a substring is wonderful exactly when the XOR of the two sets has zero or one bit set.

Walk the word once, keeping a count of each running flag set seen so far, starting with the empty set at position zero. At each letter, update the running set. Then add:

- the count of the same set, which covers substrings with no odd letter; and
- the count of each set that differs from the current one in exactly one of the ten bits.

Then record the current set in the table.

On `abc`, the running sets are 0, 1, 3 and 7, one bit per letter:

| Letter | Running set | Pairs added | Total |
|---|---|---|---|
| a | 1 | with 0 (the substring a) | 1 |
| b | 3 | with 1 (the substring b) | 2 |
| c | 7 | with 3 (the substring c) | 3 |

The answer is 3. Each letter checks ten bit flips and one equal set, so the work is O(10 · n) time, with a table of 1,024 counts: O(2^10) space.

Counts can reach about n²/2, which is about 5 billion for 100,000 letters, so the total needs 64 bits.
