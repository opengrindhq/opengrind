## Pattern

Sort by one quantity so its minimum is known at every step, and keep the k largest of the other in a min-heap.

## Key insight

Take the workers from the highest efficiency down, and let the current one be the lowest allowed. Everyone passed stays allowed, so the widest team is the k fastest so far. A heap keeps those k by dropping its slowest.

## Questions that lead there

1. Show `question`. What two things decide a team's performance, and how can one worker help one and hurt the other?
2. Suppose the lowest efficiency you accept is fixed. Who may join, and which of them do you want?
3. How could you be sure to try the best team's own lowest efficiency? Show `sort-each-time`, then step through it.
4. Compare two rows of the grid, one above the other. What changed, and what was sorted again for nothing?
5. Think of a performance as a box: total speed wide, lowest efficiency high. As you go down the line, what happens to the height?
6. Does anyone who was allowed ever stop being allowed?
7. When there is one worker too many, who leaves, and why can they never be needed again? Show `box`, then step through it.
8. What if the worker who just joined is the slowest? Is that step's box too big or too small?
9. Does the team need k workers before it counts?

## Traps

- **Taking the k fastest workers.** Ask: "What is the lowest efficiency on that team?" Let them run `speed-first-trap`.
- **Waiting until k workers are held.** Ask: "May a team be smaller than k?" Let them run `smaller-team-wins`.
- **Taking the modulo before comparing.** Ask whether a larger number always leaves a larger remainder. Let them run `modulo-comparison-trap`.
- **Dropping the fastest instead of the slowest.** Ask which speed the box can best do without. Let them run `example-4`.
- **Leaving the total alone when someone leaves.** Ask what the total should be after each drop. Let them run `example-1`.

## Prerequisites

- Sorting pairs by one of their two values.
- Heaps, in particular keeping the k largest values.
- 64-bit integers, and what a modulo does to the order of numbers.
