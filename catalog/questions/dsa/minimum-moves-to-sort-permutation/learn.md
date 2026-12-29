## Pattern

Count what can stay instead of what must move. A list of positions then turns a question about order into one walk over the values.

## Key insight

The values that never move end up side by side in the sorted array. So they are consecutive values, already in the right order. Every other value moves exactly once.

## Questions that lead there

1. Show `question`. After one move, where can the moved value be? Where can it never be?
2. Is it easier to count the values that move, or the values that stay?
3. In this array 2, 3, 4 and 6 already rise. Could we leave all four and move only 1 and 5? Let them predict, then show `left-alone` one stage at a time.
4. Why did the 6 have to move, when it stood last from the start?
5. So what do the values we leave alone look like in the sorted array? Can a number be missing between them?
6. Say we leave 2, 3 and 4. In what order do you move the others so that each moves only once?
7. How can you tell quickly if 4 stands to the right of 3? What would you store?
8. Show `chain`, then step through it. What does an arrow to the left mean?
9. When the run breaks at 5, why is it safe to forget the old run and start again?
10. The longest run is 3 long. How do you get the answer from it?

## Traps

- **Leaving any rising values alone.** Ask what happens to the number that was skipped. Let them run `lis-trap`.
- **Comparing neighbours in the array.** The walk goes from value to value, not from place to place. Let them run `best-inside-five`.
- **Not starting again at a break.** Ask if values on both sides of a break can stay together. Let them run `pairs-flipped`.
- **Using the last run, not the longest.** Let them run `block-at-end`.
- **Thinking the run must start at 1.** Smaller values can go to the front. Let them run `example-4`.
- **Asking for values that touch.** Other values may stand between them, since those move away. Let them run `example-4`.
- **Returning the length of the run.** That counts the values that stay. Let them run `example-1`.

## Prerequisites

- What a permutation is: every number from 1 to `n`, once each.
- Storing where each value sits, so it can be looked up in one step.
- Keeping a running length and the best one so far in a single pass.
