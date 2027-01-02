## Pattern

A linear scan from the end: read the list backwards and stop at the first match.

## Key insight

A match is the last one only if every number after it misses. Reading from the end checks those numbers first, so the first match we meet is the answer. The answer -1 is only known after position 0 has missed.

## Questions that lead there

1. Show `question`. The value 8 appears twice. Which position do we return?
2. Read from the front and meet a match. Can we return it yet? What could still change?
3. So what should we save, and when do we replace it? Show `latest-match`, then step through it.
4. In that run the answer was saved at position 2. Why did we have to keep reading?
5. Which numbers would we need to know about to be sure of a match at once?
6. Where should we start, so that we have already read those numbers?
7. We reach a match that way. Is there any reason to read on? Show `from-the-end`, then step through it.
8. Now `x` isn't in the list. When can we return -1? Show `no-match`, then step through it.
9. How many numbers do we read in the worst case? Is that fewer than the first approach?

## Traps

- **Returning the first match from the front.** Ask whether another match could follow. Let them run `first-match-trap`.
- **Ending the loop before position 0.** The condition says `i > 0`. Ask which number is never read. Let them run `front-only`.
- **Returning -1 at the first miss.** The return sits inside the loop. Ask what is known about the numbers not read yet. Let them run `small-min`.
- **Starting the saved position at 0.** Ask what comes back when nothing matches. Let them run `single-miss`.

## Prerequisites

- Lists and positions counted from 0.
- A loop that counts down, and one that can return before it ends.
