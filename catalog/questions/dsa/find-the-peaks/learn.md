## Pattern

A linear scan that settles each position from the heights right beside it.

## Key insight

Only its two neighbours decide if a position is a peak. So one visit settles it, and one pass finds them all.

## Questions that lead there

1. Show `question`. Which positions are peaks here, and how did you decide?
2. Can the first or the last position ever be a peak? Why not?
3. What two tests must a position pass?
4. Suppose you run only the left test first. Show `left-test`, then step through it. What do you know about a position that is crossed out?
5. What is left to ask about the ones that were kept? Show `right-test`, then step through it.
6. How long can the list between the two passes get?
7. Which heights did you need to settle one position? So do you need the second pass?
8. Show `one-walk`, then step through it. Before each step, ask whether position `i` will turn green.
9. The two 7s are the tallest heights. Why is neither a peak? What if ties counted? Show `tie-trap`, then step through it.
10. Where must the walk start and stop, so that both neighbours always exist?

## Traps

- **Letting ties count.** Ask: "Is either of two equal heights taller than the other?" Let them run `plateau-trap`.
- **Counting an end.** A tall first position is still not a peak. Let them run `example-2`.
- **Testing one side only.** The heights may still be rising. Let them run `rising-run`.
- **Stopping at the first peak.** The question asks for all of them. Let them run `twin-peaks`.

## Prerequisites

- Lists, positions counted from 0, and a loop over them.
- The difference between "greater than" and "at least".
