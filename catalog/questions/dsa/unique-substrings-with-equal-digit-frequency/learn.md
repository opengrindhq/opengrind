## Pattern

Fix the start, extend the end one digit at a time with running counts, and keep each balanced text in a set.

## Key insight

Moving the end by one changes exactly one count. So the balance check needs only the ten counts, not the whole substring again. The set makes equal texts count once.

## Questions that lead there

1. Show `question`. Why is the whole string balanced, but not the row under it? Why do the last two rows count once?
2. How many substrings do four digits have? How would you check them all with no cleverness?
3. You have just counted the digits of 112. The next substring is 1122. How many counts change?
4. So what can you keep while the end moves, and when must you start again from empty counts?
5. With the counts in hand, how do you tell that a substring is balanced? What do you do with a digit whose count is zero?
6. Show `extend` and step through its first row. At 112 the counts are uneven. Should you give up on this start?
7. Take one more step. What did that digit do to the counts?
8. Step to the start of the second row. The text is 1 again. Should it count, and how would you know?
9. Now suppose we only add one to a counter for each balanced substring. Show `positions` and step through it. Which cells are counted but shouldn't be?
10. Go back to `extend` and step to the end. Which cells stayed out of the set, and why?

## Traps

- **Stopping at the first unbalanced substring.** Ask whether another digit could even the counts out. Let them run `example-1`.
- **Comparing all ten counts.** Ask what the counts of the nine absent digits are when the string is a single 7. Let them run `example-3`.
- **Counting places instead of texts.** Ask how many different substrings three 1s in a row have. Let them run `repeats-trap`.
- **Turning each substring into a number.** Ask whether 0 and 00 are the same text, and whether they are the same number. Let them run `two-zeros`.

## Prerequisites

- Strings, and a substring given by its start and end.
- An array of counts, one place for each digit.
- A set, and why it keeps equal items once.
