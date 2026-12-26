## Pattern

A sliding window with a map of counts. It takes in one value on the right each time. It drops values on the left while the part has too many different ones. Then, with exactly `k` different values, it drops the left value while it is spare.

## Key insight

When a part works, its counts are still good. A left value with another copy in the part is spare, so it can go and the part still works. When no spare is left, this is the shortest part with this end. A start that was dropped never needs another look.

## Questions that lead there

1. Put up `question`. What must a part hold to work, and what do we return?
2. How would you find the shortest part with no cleverness at all? Put up `every-start` and step through it. Why can each walk stop at the first part that works?
3. Look at two walks in a row. Which values does the second one read again?
4. Once a part works, what happens to the number of different values if you drop its left value?
5. What must you remember about the part to know that without reading it all again?
6. Put up `trim` and step to where 2 joins. Why can't the 4 go yet?
7. Step to the end. Two values go. Why does the first one go, and why the second?
8. Look at a crossed-out start. Could it be part of the answer with a later end? Why not?
9. Put up `ties` and step through it. Why does the brace never move?
10. Put up `first-fit` and step through it. What should this code have done before it returned?
11. How many times can each value join the part, and leave it? What does that say about the total work?

## Traps

- **Returning the first part that works.** Ask: "Is the left value there twice?" Let them run `first-window-trap`.
- **Taking the last of equally short parts.** Ask: "Two parts are equally short. Which one do we return?" Let them run `tie-break-trap`.
- **Dropping only one spare copy.** Ask: "You dropped one spare value. Is the next one spare too?" Let them run `best-inside`.
- **Leaving a count of zero in the map.** Ask: "After the last copy of a value leaves, does the map still count it?" Let them run `negatives`.

## Prerequisites

- Lists indexed by position from 0.
- Hash maps for counting copies.
- Adding up the work of a whole pass, not one step.
