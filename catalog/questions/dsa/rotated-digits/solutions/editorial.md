## Check each number's digits

Take the numbers from 1 to n one at a time. Each digit has a fixed fate after a turn. The digits 0, 1 and 8 turn into themselves. The digits 2 and 5 swap with each other, and so do 6 and 9. The digits 3, 4 and 7 can't turn into a digit at all.

A number is good when none of its digits is 3, 4 or 7, and at least one of its digits is 2, 5, 6 or 9. The first rule says the number is valid. The second says it changed.

Up to n = 10,000 a number has at most five digits, so checking one takes only a handful of steps. There are n numbers to check, so the work is O(n log n) time and O(1) extra space. That is far inside the limit, so no cleverer method is needed here.

Take n = 20 as a walkthrough:

| Number | Digits | Result |
|---|---|---|
| 1 | 1 | Valid but unchanged, so no |
| 2 | 2 | Turns into 5, so yes |
| 3 | 3 | Can't turn, so no |
| 12 | 1, 2 | 2 turns into 5, so yes |
| 13 | 1, 3 | 3 can't turn, so no |
| 20 | 2, 0 | Turns into 50, so yes |

Counting the yes answers from 1 to 20 gives nine: 2, 5, 6, 9, 12, 15, 16, 19 and 20.
