## Pattern

A sliding window with a count for each required word. It takes in one word on the right each time. While every required word is in, it notes the length and drops one word on the left.

## Key insight

When a run works, the counts say whether it still works without its leftmost word. A start is dropped only after its shortest working run is measured, so it never needs another look.

## Questions that lead there

1. Put up `question`. What must a run hold to work, and what do we return?
2. How would you find the shortest run with no cleverness at all? From one start, when can you stop walking right?
3. Look at the walks from two starts in a row. Which words does the second one read again?
4. Say a run works. Which words could you drop from its left end and still have it work?
5. What must you remember about the run to know that without reading it all again?
6. Put up `trim` and step to where egg joins. How long is the run that works, and is it the shortest?
7. Step through the three drops that follow. Why was each word allowed to go, and why does the last one stop the trimming?
8. Look at a row with crossed-out cells. Why can that start be forgotten?
9. Step to the end. Which run gives the answer, and when was it measured?
10. Put up `first-cover` and step through it. What should this code have done before it returned?
11. How many times can each word join the run, and leave it? What does that say about the total work?

## Traps

- **Returning the first run that works.** Ask: "Could a shorter run come later?" Let them run `first-cover-trap`.
- **Dropping only one word each time.** Ask: "You dropped a word and the run still works. Can the next one go too?" Let them run `middle-run`.
- **Keeping a set of the words seen, with no counts.** Ask: "You dropped one copy. Is another copy still in the run?" Let them run `repeats-at-end`.
- **Measuring after the trimming has stopped.** Ask: "Does the run still hold every required word at that moment?" Let them run `wide-gap`.

## Prerequisites

- Lists indexed by position from 0.
- Hash maps for counting copies, and sets for asking whether a word is required.
- Adding up the work of a whole pass, not one step.
