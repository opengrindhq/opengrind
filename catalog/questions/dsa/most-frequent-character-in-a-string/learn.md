## Pattern

Frequency counting: count every item once, then read the items again in order and use the final counts to choose.

## Key insight

Choose only when every count is final. Then read the string from the front and replace the best only for a strictly larger count. On a tie, the character that appears first is already the best, so it stays.

## Questions that lead there

1. Show `question`. Which letters appear most here, and which one should we return?
2. How would you find it with no cleverness at all? Show `count-each`, then step through it.
3. How many letters does each step read? How many reads is that for 100,000 characters?
4. Two positions hold z. What did the second read of the whole string tell us?
5. So how many times does each character need to be counted? Can one pass do it for all of them?
6. Could we also pick the winner during that pass? Show `too-early`, then step through it.
7. It returned z. Which letter reached 2 first, and which letter appeared first?
8. When is it safe to choose? Show `two-passes` and step through the first pass.
9. The counts say that y and z tie. What can we read to see which came first? Step through the second pass.
10. When z ties with y, why does the best stay the same?

## Traps

- **Replacing the best on a tie.** Ask which of two tied characters should stay. Let them run `two-letters-tie`.
- **Choosing while still counting.** Ask whether the first to reach a count is the first to appear. Let them run `example-4`.
- **Reading the counts in character order.** Ask what order an array of counts is in, and what order the question cares about. Let them run `distinct-letters`.
- **Treating upper and lower case as one letter.** Ask how many different characters the string holds. Let them run `case-late`.

## Prerequisites

- Reading a string one character at a time.
- Keeping a count for each item, in a hash map or in an array with a slot for each character code.
