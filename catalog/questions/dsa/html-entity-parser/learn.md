## Pattern

A single walk from the left that reads from the input and writes to a separate output, matching fixed codes on the way.

## Key insight

A decoded character is written to the output and never read again, so it can't become part of a new code. A code can only start at an ampersand, and it has 4 to 7 characters. So four looks at each ampersand are enough.

## Questions that lead there

1. Show `question`. Which parts of this text would you change, and which stay?
2. What is the first way that comes to mind to replace all six codes?
3. Show `in-turn`. Before stepping, ask which characters of this text form a code. Then step to the first replacement.
4. What does the text spell now? What will the next replacement do? Step on and check.
5. Where did the false code come from? What was the second replacement reading that it should not have read?
6. How could we keep the characters we wrote apart from the characters we still have to read?
7. Show `walk`, then step through it. Why does the new ampersand cause no trouble this time?
8. Which characters make the walk stop and look closer? How long can a code be?
9. Show `pieces`, then step through it. How many looks does one ampersand need at most?
10. All four looks failed at the first ampersand. How far should the walk move now, and what would a bigger jump skip?
11. How much work is one step at most? What does that make the whole walk cost?

## Traps

- **Replacing the ampersand code first.** Ask: "What does the next replacement read?" Let them run `double-decode-trap`.
- **Forgetting the semicolon.** Matching only the name decodes text that is not a code. Let them run `no-semicolon`.
- **Ignoring capital letters.** Ask whether a code in capitals is on the list. Let them run `case-matters`.
- **Jumping past a piece that failed.** If no code starts at an ampersand, only that ampersand is settled. Copying the longest piece and jumping past it cuts the next code in half. Let them run `example-4`.

## Prerequisites

- Reading a stretch of a string by its start and length.
- Looking up a value by its key in a hash map.
- A loop that can move forward by more than one place.
