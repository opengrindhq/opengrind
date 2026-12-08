## Pattern

A window of fixed size that moves along a sequence. Each new position differs from the one before by a single item entering and a single item leaving.

## Key insight

Consecutive windows overlap in almost everything. Only the letter at each end changes, so the answer for the next window can be found from the answer for the current one with two small updates. Recounting the whole window at each position throws that away.

## Questions that lead there

1. How many letters are different between one window and the next?
2. When the window moves, which letters are added and which are removed?
3. If the count changes by only one at each step, how could that help you keep the best?
4. Where is the first window, and does it need to be compared with the best?
5. What is the last window, and how does the loop reach it?

## Traps

- **Dropping the last window.** Ask: "Which window is the final one, and does the loop get there?" Let them run `best-at-end`.
- **Forgetting the first window.** Ask: "Could the best window be the first one?" Let them run `best-at-start`.

## Prerequisites

- Looping over indexes of a string.
- Counting matches with a set of letters.
- Keeping a running total and a running best.
