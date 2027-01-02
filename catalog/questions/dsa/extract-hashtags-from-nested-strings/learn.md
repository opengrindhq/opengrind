## Pattern

A single pass over a string, where each match is decided by the characters right beside it.

## Key insight

Whether a hash sign starts a hashtag depends only on the character before it and the one after it. The start of the string counts as a space.

## Questions that lead there

1. Show `question`. Why are these two strings returned, and the other two not?
2. Is every hash sign the start of a hashtag? What about the one in `a#b`?
3. If you cut a string at its spaces, where in a word must a hashtag's hash sign be? Show `cut-words`, then step through it.
4. How many characters of each word did we really need?
5. In `a#b #c`, the first word fails. Can we drop the string yet?
6. In `#g #h`, the first word passes. Do we need the second?
7. What did cutting the string tell us about a hash sign? Could we find that out without the cut?
8. So which two characters decide it? Show `two-sides`, then step through it.
9. What should we do when the hash sign is the first character, or the last?

## Traps

- **Keeping any string with a hash sign.** Ask what comes before the hash sign in `a#b`. Let them run `lone-hash`.
- **Checking only the first hash sign.** Ask what happens when the first one fails. Let them run `mid-word-hash`.
- **Checking only the very start of the string.** Ask whether a hashtag can come later. Let them run `digit-tag`.
- **Adding the string once for each hashtag.** Ask how many times `wow #Coding #2024` should come back. Let them run `example-1`.
- **Reading past the end.** Ask what comes after the hash sign in `x #`. Let them run `example-2`.
- **Removing repeated strings.** Ask what happens when a string appears twice in the rows. Let them run `duplicates`.

## Prerequisites

- Loops inside loops, over rows and then strings.
- Reading the character at a position, and checking that the position exists.
