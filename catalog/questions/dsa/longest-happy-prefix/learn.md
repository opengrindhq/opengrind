## Pattern

Match a string against its own start in one walk, with a prefix table (the prefix function of KMP).

## Key insight

When the next letter breaks a match, the letters just matched are the start of the string itself. So the table, already filled for the start, says how many of them can be kept.

## Questions that lead there

1. Show `question`. Which runs of letters both start and end this string?
2. Can the two copies overlap? Ask for the answer on "aaaa".
3. How would you find the longest with no cleverness at all? Show `every-length`, then step through it.
4. What does it mean when a row agrees with the top row in every column?
5. For 100,000 letters, how much is read again and again?
6. Suppose three letters of a row matched and the fourth differs. What do you already know about those three letters of the string?
7. Which lower row could still fit, and how many of the matched letters would it keep? Where could you look that up?
8. Show `one-walk`, then step through it. Stop when the first letter turns blue and ask why it isn't read again.
9. Why is it safe to jump over a row there?
10. What does the last number in the table tell you?
11. How often can the match length fall, if it grows by at most one per letter?

## Traps

- **Looking for a repeat in the middle.** Ask whether the match has to reach the end of the string. Let them run `inner-repeat-trap`.
- **Comparing only the outer letters.** Ask whether a longer match needs the first and last letters to be the same. Let them run `first-letter-trap`.
- **Starting over after a mismatch.** Ask which of the matched letters can still start a match. Let them run `fallback-trap`.
- **Counting the whole string.** Ask what the longest allowed length is. Let them run `one-letter`.

## Prerequisites

- Prefixes and suffixes of a string, and comparing them letter by letter.
- Reading a value from an array that the same loop is filling.
