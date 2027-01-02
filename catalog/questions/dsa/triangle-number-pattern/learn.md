## Pattern

Simulation: make the rows one at a time, each from its own row number.

## Key insight

The row number is used twice. It is the text to write, and it is the number of copies. So row `i` can be made from `i` alone, and a loop from 1 to `n` makes every row in order.

## Questions that lead there

1. What is in each row here? Show `question`.
2. What does row 7 look like? How did you know without writing the six rows above it?
3. So the row number tells you two things. What are they? Let them answer, then show `copy-by-copy` and step through the first two rows.
4. What does the row hold before its first copy is added? What tells the inner loop when to stop? Step to the end.
5. What comes out for `n = 0`? Does the loop need a special case for it?
6. How many characters long is row 9? And row 10? Let them answer, then show `ten-rows` and go to the last two steps.
7. What if we find one character for each number, by counting on from the character 0? Which row fails first? Let them work it out, then show `out-of-digits`.
8. How many copies do we write in all for `n = 10`? Show the last step of `ten-rows` again and count the filled cells by row. Could any method write fewer?

## Traps

- **Using one character for the row number.** Rows 1 to 9 are right, so `nine-rows` still passes. Let them run `ten-rows`, where row 10 is ten colons.
- **Counting characters instead of copies.** A row cut at its row number in characters is right up to row 9. Let them run `ten-rows` and count the characters of row 10.
- **Adding numbers instead of text.** Adding 2 to 2 gives 4, not 22. One copy has nothing to add to, so `one-row` still passes. Let them run `two-rows`.
- **Starting at 0.** Row 0 would be an empty string at the top of the list. Let them run `one-row` and count the rows.
- **Stopping one row short.** The last row number has to be included. Let them run `one-row`, which would return an empty list.

## Prerequisites

- A loop inside a loop.
- Turning a number into text, and adding text to the end of a string.
- Adding to the end of a list.
