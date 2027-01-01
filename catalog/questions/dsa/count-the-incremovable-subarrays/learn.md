## Pattern

Two pointers moving the same way: the start of the removed part, and the first end that works for it.

## Key insight

For one start, if an end works then every later end works. As the kept front grows, its last value rises, so the first end that works never moves left.

## Questions that lead there

1. Show `question`. If you cut out a part, what must be true of the values left over?
2. How would you count these parts with no cleverness at all? Show `every-cut`, then step through it.
3. Look at the green cells in any row. Where do they always sit, and why?
4. So what is the one thing you need to find for each start?
5. How long can the kept front be? How long can the kept back be? Show `rising-ends`, then step through it.
6. The front rises and the back rises. What else has to hold where they meet?
7. Keep one more value in front. Could an end that failed before work now?
8. What does that let you do with the end as the start moves on? Show `first-end`, then step through it.
9. What if the whole array already rises?

## Traps

- **Treating equal neighbours as rising.** Ask whether 1, 1 may stay. Let them run `all-ones-trap`.
- **Checking the two kept parts only on their own.** Ask what is left when only the 15 goes from 10, 20, 15, 16. Let them run `dip-in-the-middle`.
- **Forgetting the removals that keep nothing in front.** Ask what happens when the cut starts at position 0. Let them run `example-1`.
- **Forgetting the removals that keep nothing behind.** Ask whether the cut may reach the last position. Let them run `two-falling`.
- **A count that is too small a type.** In C++ or Java, ask how many parts 100,000 rising values have. Let them run `long-increasing-large-values`.

## Prerequisites

- Arrays and a single pass over them.
- Counting the positions from `j` to the end: `n - j`.
