## Exclusive-or everything

Start with 0. Exclusive-or each value into it, one at a time. Exclusive-or of a value with itself is 0, and 0 changes nothing, so every pair cancels no matter where its two copies sit. What is left is the single value.

Take `[7, 3, 5, 3, 7]`:

| Value | Running result |
|---|---|
| start | 0 |
| 7 | 7 |
| 3 | 7 xor 3 = 4 |
| 5 | 4 xor 5 = 1 |
| 3 | 1 xor 3 = 2 |
| 7 | 2 xor 7 = 5 |

The answer is 5.

The list is read once, so the time is O(n). The running result is one number, so the extra space is O(1). Keeping a set of values seen so far also finds the answer, but its memory grows with the list, which breaks the rule.

Pairing neighbours does not work: the two copies of a value need not sit next to each other.
