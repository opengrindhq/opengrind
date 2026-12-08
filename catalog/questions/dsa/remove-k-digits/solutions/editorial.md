## Remove one digit per round

Each removal should take the first place where the digits go down, that is, a digit bigger than the one after it. Removing the bigger digit there lowers the number the most. If the digits never go down, the number is non-decreasing, and the last digit is the one to drop. Repeat k times, then strip leading zeros.

This is correct. Each round scans the string and then rebuilds it, so the time is O(n × k), and the space is O(n). For 10^5 digits that is far too slow.

## Monotonic stack

Read the digits left to right and keep the digits you want on a stack. Before you push a digit, pop every bigger digit on top, as long as removals are left. Each pop uses one removal and makes the number smaller at the place that matters most. When the digits run out, cut any removals still left from the top, because the stack is then non-decreasing and the largest digits sit at the end. Last, strip leading zeros, and answer 0 if nothing is left.

Each digit is pushed once and popped at most once, so the time is O(n). The stack holds at most n digits, so the space is O(n).

Walk through `52611` with two removals, the first example:

| Digit read | Removals left | Stack after the step |
|---|---|---|
| 5 | 2 | 5 |
| 2 | 1 | 2 (the 5 is popped, since 5 > 2) |
| 6 | 1 | 2, 6 |
| 1 | 0 | 2, 1 (the 6 is popped, since 6 > 1) |
| 1 | 0 | 2, 1, 1 |

No removals are left, so the answer is 211.
