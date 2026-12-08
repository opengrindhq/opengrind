## Pattern

Find a position in a string, then change only the part up to that position.

## Key insight

The rule only touches the characters from the start up to the first matching letter. Everything after it is copied over unchanged, so the search decides exactly how much to reverse.

## Questions that lead there

1. What happens to the word when the letter isn't in it at all?
2. Which occurrence of the letter does the rule care about?
3. Which characters are inside the reversed part, and does the letter itself belong in it?
4. Once you know where the reversed part ends, what happens to the rest of the word?
5. How could you find that position in a single scan from the left?

## Traps

- **Using the last occurrence.** Ask: "Which occurrence does the rule name?" Let them run `repeated-letter`.
- **Leaving the letter out.** Ask whether the letter moves when the front is reversed. Let them run `two-letter-end`.
- **Changing a word with no match.** Ask what the rule says when the letter is missing. Let them run `missing-letter`.

## Prerequisites

- Finding a character in a string.
- Reversing a part of a string.
