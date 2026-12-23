## Pattern

Matching one string inside another, where a table built from the short string saves going back in the long one.

## Key insight

When a match breaks, the letters matched so far are the front of the needle. So the needle alone says how many of the last ones can begin the next match.

## Questions that lead there

1. Show `question`. What has to agree for the needle to be at a position?
2. How would you find it with no cleverness at all? Show `every-start`, then step through it.
3. What is the last start worth trying? What if the needle is longer than the haystack?
4. Stay on the start that matched four letters. Which haystack letters do you know now, without looking at them?
5. Could the last few of those letters be the beginning of a new match? How many of them?
6. Can you work that out before reading the haystack? Show `table`, then step through it.
7. When a letter differs in the middle of a match, which entry do you look at, and what do you keep?
8. Show `slide`, then step through it. Why is it safe to skip the start in between?
9. When the match is complete, how do you get from the last letter's position to the start?

## Traps

- **Checking only the first letter.** Ask what else has to agree. Let them run `first-letter-trap`.
- **Skipping the last start.** Ask where a needle at the very end of the haystack begins. Let them run `match-at-end`.
- **Starting from zero after every mismatch.** Ask which of the letters just read could still begin a match. Let them run `example-4`, then `partial-then-match`.
- **Returning where the match ends.** Ask which letter has just been read when the match is complete. Let them run `example-1`.

## Prerequisites

- Strings, positions counted from 0, and a loop inside a loop.
- What a prefix and a suffix of a string are.
