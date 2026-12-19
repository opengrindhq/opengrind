## Pattern

Backtracking: build an answer one pick at a time, go deeper, then take the pick back and try the next. Fix the order of the picks, so each answer is built once.

## Key insight

Build every combination smallest first. If a call may only take the last candidate or a bigger one, each combination has exactly one path, so none repeats. Passing the same position down still lets a candidate be reused, and in a sorted list the first candidate that doesn't fit ends the loop.

## Questions that lead there

1. Show `question`. If you take a 4 first, what is left to reach, and what can you take next?
2. How would you find every combination with no cleverness at all? What does each step remember?
3. Show `every-order`, then step through it. How many times does 2, 2, 3 reach 0? Why?
4. Which pick made the first repeat? What had been taken just before it?
5. If every combination were built with its numbers sorted, how many ways would there be to build 2, 2, 3?
6. So when a 3 has been taken, which candidates may come next? And after a 2?
7. Show `start-index`, then step through it. What happens to the branches that made repeats?
8. Why may the next call start at the same candidate, and not the one after it?
9. The candidates are sorted. Once one is too big for what is left, what about the rest?
10. The list of picks is shared by every call. What must a call do before it tries its next candidate?

## Traps

- **Each candidate used once.** Ask whether a number may repeat in a combination. Let them run `reuse-needed`.
- **Every candidate at every step.** Ask how many times the set 2, 3, 5 would come out. Let them run `orders-trap`.
- **Stopping early without sorting.** Ask what the loop may assume when it stops at a too-big candidate. Let them run `unsorted-input`.
- **No combination at all.** Ask what to return when nothing adds up to the target. Let them run `no-answer`.
- **Forgetting the take-back.** Ask what the list of picks holds when the loop moves to its next candidate.

## Prerequisites

- Recursion, and how each call keeps its own amount left.
- A list that grows as a search goes deeper and shrinks as it comes back.
