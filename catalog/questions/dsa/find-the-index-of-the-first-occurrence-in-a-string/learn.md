## Pattern

Finding one string inside another, where a failed attempt still tells you something about the letters that were already read.

## Key insight

After a mismatch, the letters you have read are not wasted. Some of them can still start a match, and a table built from the short string says which ones.

## Questions that lead there

1. If an attempt fails at its fourth letter, which letters of the haystack do you know?
2. Could any of those known letters begin a new match, and which ones?
3. Can you work that out from the needle alone, before reading the haystack?
4. What do you need to store so you never reread a letter of the haystack?
5. What position should you report when the match is complete?

## Traps

- **Checking only the first letter.** Ask what has to agree for a position to be a match. Let them run `first-letter-trap`.
- **Skipping the last start.** Ask where the last possible start is for a needle at the end of a haystack. Let them run `match-at-end`.
- **Restarting from zero after every mismatch.** Ask what you already know about the letters you just read. Let them run `partial-then-match`.

## Prerequisites

- Strings and nested loops over positions.
- Comparing prefixes and suffixes of a string.
