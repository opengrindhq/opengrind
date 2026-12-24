## Pattern

Column addition from the right-hand end, with one carry passing from each column to the next.

## Key insight

A column needs only one thing from the column on its right: a carry of 0 or 1. Its total is at most 19, so it writes one digit and carries at most 1. Write the digits at the end of a list and turn it around once, so no digit is copied again and again.

## Questions that lead there

1. Show `question`. What stops you from turning the strings into integers when they have 10,000 digits?
2. How do you add 95 and 5 on paper? Which column comes first, and why?
3. What is the largest total one column can have? What does it write, and what does it pass on?
4. How do you get the digit and the carry from the total? Show `columns`, then step through it.
5. In the thousands column `num2` has no digit. What does the column add now?
6. Both strings are used up. How do you know whether you are done? Show `carry-lost`, then step through it.
7. The digits come out from the ones up. What does it cost to put each one at the front of a string? Show `copies`, then step through it.
8. Where could you put each digit so that nothing moves? What is left to do at the end? Show `append`, then step through it.

## Traps

- **Stopping at the end of the first string.** Ask: "What happens to the extra digits when the second string is longer?" Let them run `uneven`.
- **Dropping the last carry.** Ask: "What does the carry out of the leftmost column become?" Let them run `final-carry`.
- **Copying the leftover digits unchanged.** Ask: "What if a carry is waiting when the shorter string ends?" Let them run `carry-into-tail`.
- **Forgetting to turn the digits around.** Ask which digit was written first. Let them run `example-1`.

## Prerequisites

- Adding decimal numbers column by column.
- Reading a string by position, from its end.
- The quotient and remainder of dividing by ten.
