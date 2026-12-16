## Pattern

A sliding window. It grows on the right, and its left edge moves forward only when a repeat forces it.

## Key insight

When a repeat appears, only the old copy and the characters before it must go. The rest of the run is still free of repeats. So the left edge moves forward and never back.

## Questions that lead there

1. Put up question. What makes a run of characters count, and what is asked for?
2. How would you check every piece? Put up pieces and step through it. Why do the crossed-out pieces fail, and how many pieces are there for a long string?
3. From one start, when can you stop stretching the piece? Put up walks and step through it. Why can the rest of a row be crossed out with no check, and which characters get read again?
4. When the second copy of a character arrives, which characters in the run are still safe to keep?
5. Put up window and step through it. What moves at each step, and what does the table remember? Why is every piece in a column settled by one step?
6. Put up behind and step to the end. The old copy lies before the left edge. Should the left edge move, and what would the red piece bring back?
7. How far can each edge travel across the string? What does that say about the total work?

## Traps

- **Moving the left edge back.** Ask: "Can the left edge ever get further left?" Let them run `repeat-behind-trap`.
- **Stopping one character short.** Ask: "Which character does your loop look at last?" Let them run `tail-window-trap`.
- **Restarting at the repeat.** Ask: "Which characters before the repeat are still free of repeats?" Let them run `restart-trap`.
- **Counting distinct characters.** Ask: "Does the run have to be made of neighbours?" Let them run `distinct-count-trap`.

## Prerequisites

- Strings as sequences of characters, and indexing into them.
- Using a map or set for quick lookup.
