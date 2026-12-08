## Check every version

Check version 1, then 2, then 3, and stop at the first bad one. This is correct, because the first version that tests bad is the first bad version. But with 2 billion versions, it can take that many calls. That is far too many.

## Halve the range

Keep a low end and a high end, with the answer always between them. Start with 1 and n. Check the middle version.

- If the middle is bad, the answer is the middle or something before it. Move the high end onto the middle, and keep it, because it may be the answer.
- If the middle is good, the answer is after it. Move the low end to one past the middle.

Stop when the two ends meet. That version is the answer. Each check halves the range, so the search takes about log2(n) calls: at most 31 for n up to 2^31 - 1. The middle is worked out as the low end plus half the gap, so the sum of two large ends never overflows.

## A walk-through

Take n = 9, with version 6 the first bad one. The range starts at 1 to 9.

| Low | High | Middle | Check | Action |
|---|---|---|---|---|
| 1 | 9 | 5 | good | low moves to 6 |
| 6 | 9 | 7 | bad | high moves to 7 |
| 6 | 7 | 6 | bad | high moves to 6 |

The ends meet at 6, so 6 is the answer. Three checks, instead of six.
