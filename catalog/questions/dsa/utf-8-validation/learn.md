## Pattern

One pass that keeps a single number, the bytes still owed. That number is the state: it says which test the next byte must pass.

## Key insight

The first byte of a character says how many more bytes follow. So one count tells you what every later byte must look like: `10` while bytes are owed (a continuation byte), a new start when none are.

## Questions that lead there

1. Show `question`. Read the first row: which bit tells you that 65 is a character by itself?
2. Look at 195, the second row. How does it start, and how many bytes does that promise?
3. Is 169 a legal byte? What would you need to know before you could say?
4. So what one number would you carry from byte to byte?
5. When does that number go up, and when does it go down? Show `pay-off`, then step through it.
6. A byte is owed and 65 arrives. What should happen? Show `too-soon`, then step through it.
7. Nothing is owed and a byte starts with `10`. What then? Try 65, 128, 66 by hand.
8. How would you get only the first three bits of a byte in code?
9. Every byte passed its test. Is the list surely valid? Show `cut-off`, then step through it.
10. A byte starts with five ones. Could you just take five as the length? Show `five-ones`, then step through it.

## Traps

- **Returning true when the loop ends.** Ask: "After the last byte, is any character still waiting?" Let them run `truncated-tail`.
- **Using the count of leading ones as the length.** Ask: "What does the statement say about a byte that starts with five ones?" Let them run `five-byte-leader`.
- **Letting a continuation byte start a character.** A byte that starts with a one and a zero is never a start. Let them run `stray-continuation`.
- **Judging the character, not the pattern.** Only the leading bits count here. Let them run `overlong-pattern`, which is valid.

## Prerequisites

- Binary: a byte is eight bits, highest first.
- Shifting right to drop the low bits of a number.
- Walking a list once while keeping one value.
