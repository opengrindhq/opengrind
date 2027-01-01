## Pattern

A single pass over a string, carrying one small piece of state from each character to the next.

## Key insight

A letter's case depends only on how many letters come before it. One count, raised after each letter and left alone otherwise, always holds that number.

## Questions that lead there

1. Show `question`. Which characters changed, and which stayed the same?
2. Look at the `C`. Why does it come out lowercase, when the letter `b` before it became uppercase and a dash sits between them?
3. For any one letter, what do you need to know to choose its case?
4. How could you find that number with no cleverness at all? Show `look-back`, then step through it.
5. Compare two rows of that grid. What does each row repeat? How many looks is that for 100,000 characters?
6. When you move one character to the right, how much can the count change? When does it stay the same?
7. So what could you carry along instead of looking back? Show `carry-count`, then step through it.
8. Could you use the character's position and keep no count? Let them guess, then show `by-position` and step through it.
9. Do you need the whole count, or only one fact about it?

## Traps

- **Using the position, or counting every character.** Ask: "Does the digit use up a turn?" Let them run `digit-between`.
- **Starting with uppercase.** Ask how many letters come before the first one, and whether that number is even. Let them run `single-letter`.
- **Copying a letter that should be lowercase.** It may have come in as uppercase. Let them run `all-upper-run`.
- **Starting again at each word.** A space isn't a letter, so it changes nothing. Let them run `spaced-letters`.

## Prerequisites

- Looping over the characters of a string.
- Checking whether a character is a letter, and changing its case.
- Telling even from odd with a remainder.
