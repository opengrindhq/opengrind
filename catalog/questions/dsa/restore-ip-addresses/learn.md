## Pattern

Backtracking: build an answer one part at a time. Try each allowed part, follow it to the end, then take it back out and try the next.

## Key insight

A bad part can't be saved by the parts after it, so check each part the moment it is chosen. After an allowed part, what is left is the same question with one part fewer.

## Questions that lead there

1. Show `question`. How many dots go in, and what makes a part allowed?
2. How would you find every address with no cleverness at all? Show `every-cut`, then step through it.
3. At its last step, which part was bad? How much work was done before anyone noticed?
4. So when is the earliest you could check a part? Show `one-part` at its start. How many choices does the first part have?
5. Once the first part is taken, what is left to do? Step until the first address is kept.
6. One fourth part turned orange just before that. Each part was allowed, so what went wrong?
7. After an address is kept, what must happen to the list of parts before a longer choice is tried?
8. Step to `256`, then to the parts with an extra zero. Which rule does each break, and what is never tried because of it?
9. At the last step, what has happened to every way in the bottom row? What does that say about missing one?
10. How many parts can the search try at most, if the string has twenty digits?

## Traps

- **Extra zeros in front.** A part like `01` has a small value but is not allowed. Let them run `leading-zero-trap`.
- **Banning `0` itself.** Ask whether a part can be just `0`. Let them run `example-2`.
- **Values over 255.** Ask for the largest value one part can hold. Let them run `above-max-value`.
- **Stopping at four parts.** Ask whether every digit must be used. Let them run `typical-seven`.
- **Leaving a part in.** Ask what the list of parts holds when the next choice is tried, if the last one was never taken out. Let them run `typical-seven`.

## Prerequisites

- Recursion on a shorter input.
- Taking a slice of a string, and reading it as a number.
