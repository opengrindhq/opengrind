## Track the two largest digits in one pass

Only ten digits exist, so the answer is one of 0 to 9 or -1. Read the string once and keep two numbers, both starting at -1:

- `largest`, the biggest digit seen so far.
- `second`, the biggest digit seen so far that is different from `largest`.

For each digit `d`:

- If `d` is bigger than `largest`, the old `largest` becomes the new `second`, and `d` becomes `largest`.
- If `d` is smaller than `largest` but bigger than `second`, it becomes the new `second`.
- If `d` equals `largest`, it is a repeat, so nothing changes.

Letters are skipped. At the end, `second` is the answer, and it stays -1 when only one different digit appeared.

Walk through `x9y7z9`:

| Character | Digit | largest | second |
|---|---|---|---|
| x | not a digit | -1 | -1 |
| 9 | 9 | 9 | -1 |
| y | not a digit | 9 | -1 |
| 7 | 7 | 9 | 7 |
| z | not a digit | 9 | 7 |
| 9 | 9 | 9 | 7 |

The answer is 7. The second 9 is a repeat, so it changes nothing.

The scan reads each character once, so the work is O(n) time with O(1) space.
