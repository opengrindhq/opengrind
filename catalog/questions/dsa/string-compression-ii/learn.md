## Pattern

A choice at each position, where the best result for the rest depends only on the position and what budget is left. Remember those results instead of working them out again.

## Key insight

Look at the string from a position on. Either delete the letter here, or keep it and start a run. A run takes every later copy of its letter and deletes the other letters it passes over, so you only have to pick where the run ends. The rest of the answer depends only on that end point and the deletions used so far. So there are only as many distinct subproblems as positions times deletions, and each is solved once.

## Questions that lead there

1. If you knew the best answer for the rest of the string with a given budget, how would you pick the answer for the current position?
2. What two things about the current position matter for the rest of the string?
3. A run that starts here can end at many places. What does each choice cost in deletions, and what does it cost in encoded length?
4. Why would deleting the letter that helps most right now not always be the right first move?
5. How many different (position, budget) pairs can there be, and how many of them do you really need?

## Traps

- **Choosing the best single deletion each time.** Ask what the best first deletion does on a string where a later deletion joins two runs. Let them run `greedy-trap`.
- **Never deleting the letter at the start of a run.** Sometimes the best choice is to drop that letter and let a run begin after it. Let them run `lead-trap`.

## Prerequisites

- Run-length encoding: counting equal neighbours and writing the count, with no count for a single letter.
- Recursion with a memo, or filling a table from the end of the string.
- Trying every choice in a small set and keeping the best.
