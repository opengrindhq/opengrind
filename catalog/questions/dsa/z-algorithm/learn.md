## Pattern

String matching with the Z-function: one number per position says how much of the string's front matches there.

## Key insight

A match is a copy of the front of the string. So a position inside it has a twin near the front, whose number is already known. Copy that number, but only as far as the match reaches, and read on from there.

## Questions that lead there

1. Show `question`. At which positions does the pattern start?
2. How would you count them with no cleverness? Show `every-start`, then step through it.
3. Look down the columns. Which text letters were matched more than once?
4. When a check has matched three letters, what do you know about those letters of the text?
5. Join the pattern, a `#` and the text. If each position knew how many letters match the front, how would you count? Show `read-off`, then step through it.
6. Now fill those numbers. Take the match that reaches furthest right, and call it the box. Which earlier position has the same letters as a position inside the box?
7. The twin's match ends before the box does. What is the number here, and why?
8. The twin's match reaches the end of the box. Which letters are sure, and where do you start reading? Show `fill`, then step through it.
9. Look down the columns again. Why can no letter turn green twice?

## Traps

- **Jumping past a match.** Ask: "Can the next occurrence start inside this one?" Let them run `run-overlap`.
- **Copying the twin's number whole.** Ask: "What do you know about the letter just past the box?" Step the last picture to position 2, where the twin has 2 and the box has one letter left.
- **Counting a partial match.** Ask: "How long must the match be to hold the whole pattern?" Let them run `example-4`, where only one number is long enough.
- **Stopping at the copied number.** When the known letters fill the rest of the box, the match may go on. Step the last picture to position 6, where 2 grows to 4.
- **Missing the last start.** In the simple version, ask which start is the last with room for the whole pattern. Let them run `whole-word`.

## Prerequisites

- Reading a string by position, and finding the last start that leaves room.
- Comparing two strings letter by letter.
- Big-O for two nested loops.
