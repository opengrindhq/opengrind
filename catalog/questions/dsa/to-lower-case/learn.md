## Pattern

Change one character at a time, based on its code.

## Key insight

In the character codes, every capital letter has the same gap below its small-letter partner. Only the capitals fall in that range, so a fixed shift changes exactly the letters that need it.

## Questions that lead there

1. Which characters must change, and which must not?
2. Where do the codes of the capital letters start and stop?
3. What is the code of a small letter compared with its capital?
4. If you add that same gap to every character in the capital range, what else changes?
5. Check the first and last capital letter, and the characters just outside the range.

## Traps

- **Missing the last capital.** Ask whether your range includes the final letter. Let them run `boundaries`.
- **Changing everything with one bit.** Ask what happens to a symbol next to the letters. Let them run `boundaries`.

## Prerequisites

- Strings as sequences of characters.
- Character codes, at least for the letters.
