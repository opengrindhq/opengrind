## Pattern

One pass over a circular list, with the distance to each match worked out from its position.

## Key insight

The straight way to a copy and the way round the end make up the whole circle together. So the second distance is the list's length minus the first.

## Questions that lead there

1. Show `question`. From the start, which copy of the target looks nearest? Which way did you go?
2. What is one move left of position 0?
3. How would you find the answer by acting it out? Show `both-walks`, then step through it.
4. Why may the walk right stop at the first copy it meets? Why isn't that the answer yet?
5. How many moves can one walk make before it has seen every position?
6. Now you are told only that a copy sits at position 4, and the start is position 1. How many moves is it straight along the list?
7. The circle has 8 moves all the way round. How many are left for the other way?
8. So what do you need to know about a copy to get both distances? Show `measure`, then step through it.
9. What does the code return when the start already holds the target? When no word does?

## Traps

- **Using only the straight gap.** Ask: "What is one move left of the first word?" Let them run `wrap-around-trap`.
- **Stopping at the first copy in the list.** The first by position may not be the nearest. Let them run `example-4`.
- **Walking only to the right.** The nearest copy may be one move to the left. Let them run `nearest-copy`.
- **Matching the start of a word.** A longer word that begins with the target is a different word. Let them run `prefix-is-not-equal`.
- **Returning 0 when the target is absent.** Zero means the start holds it. Let them run `no-match-short`.

## Prerequisites

- Arrays and a single pass over them.
- Absolute value, and the remainder for wrapping round the end of a list.
