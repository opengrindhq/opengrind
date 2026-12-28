## Pattern

A greedy walk with a stack: write the top letter as soon as no letter still to come is smaller. A row filled from the right gives the smallest letter still to come.

## Key insight

The next letter on paper is either the top of the holding area or a letter still to come. If nothing still to come is smaller than the top, write the top now. If something is, the top must wait for it.

## Questions that lead there

1. Show `question`. At any moment, which two actions can the robot choose from?
2. Which letters could be the very next one on paper? Which ones are stuck?
3. The top is `d`, and an `a` is still to come. Should `d` be written now? Why not?
4. The top is `a`, and the smallest letter still to come is `b`. What would waiting gain?
5. So what one fact about the rest of `s` do we need at each step?
6. How could we know it for every position without reading the rest each time? Show `later`, then step through it.
7. Now put the two together. Show `walk`, then step through it. Before each step, ask whether the top goes or waits.
8. After `a` is written, `b` lies under `d`. Can `b` go before the next letter is taken?
9. What if the top equals the smallest letter still to come? Show `tie`, then step through it.
10. The loop has a second loop inside. How many times can one letter be taken, and how many times written?

## Traps

- **Waiting on a tie.** Ask what is gained by holding a letter when the best one still to come is the same. Let them run `equal-letters-trap`.
- **Comparing with the smallest letter of the whole string.** Once that letter has gone, it should no longer hold the others back. Let them run `already-sorted`.
- **Looking only at the next letter of the input.** Ask what happens when the small letter comes much later. Let them run `small-letter-last`.
- **Writing one letter at most after each take.** Ask whether the letter just uncovered could go too. Let them run `descending-run`.
- **Returning the letters in sorted order.** Ask whether a letter under a larger one can always get out in time. Let them run `example-4`.

## Prerequisites

- Strings and a single pass over them.
- A stack: a pile where you add and remove only at the top.
- Dictionary order: the first place where two strings differ decides.
