## Pattern

Two strings are read from the start, and each letter of the short one is looked for in the long one, moving only forward.

## Key insight

Matching a letter at the first chance is never worse. Anything left in the long string after the match can still be used for the rest of the short string.

## Questions that lead there

1. Take one letter of the short string. Where is its first match in the long string?
2. After that match, what part of the long string can still help?
3. Do you ever need to go back in the long string?
4. Could you keep one place in each string and move them forward together?
5. What do you do when the letters differ?

## Traps

- **Counting letters.** Ask: "Does the order of the letters in t matter?" Let them run `reversed-order`.
- **Matching by position.** Ask what happens when there are letters in between. Let them run `gapped-match`.
- **Running out of t too early.** Ask what should happen when the long string ends before the short one does. Let them run `repeats-short`.

## Prerequisites

- Strings and indexing.
- Moving two positions forward through a sequence.
