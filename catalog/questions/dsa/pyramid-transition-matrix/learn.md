## Pattern

Backtracking over whole rows, with each row's answer kept so that it is worked out once (memoization).

## Key insight

What can go on top of a row depends only on that row, never on the rows below it. So a row has one answer, however the search reached it.

## Questions that lead there

1. Show `question`. Which blocks decide what can go in each empty place?
2. If a pair can carry two blocks, which one would you take? Show `first-block`, then step through it. What went wrong, and when could you have known?
3. How would you store the patterns so that a pair's blocks are quick to find?
4. Take one row. What question do you ask about it, and what do you ask about a row that fits on top?
5. When is a row finished? When has it failed?
6. Show `every-row`, then step through it. Why is no pyramid missed?
7. Which row is worked on twice? Could its answer be different the second time?
8. What would you keep, and what would you look it up by? Show `memo`, then step through it.
9. Why keep the false answers too?
10. How many different rows of five blocks can there be with six letters?

## Traps

- **Taking the first block that fits.** Ask: "D leads nowhere here. What else could go on A and B?" Let them run `trap-first-choice`.
- **Keeping a list of blocks for each place.** Ask: "Two neighbours share a block below. Do they agree on what it is?" Let them run `trap-shared-block`.
- **Treating a pair as the same both ways round.** Ask: "Does a pattern for A then B say anything about B then A?" Let them run `two-blocks-no`.
- **Keeping no answers.** No test here is too slow for it. Ask how many times the same row could come up when most pairs carry several blocks.

## Prerequisites

- A function that calls itself on a smaller input.
- A map from a key to a list of values.
- Listing every combination of one choice from each of several lists.
