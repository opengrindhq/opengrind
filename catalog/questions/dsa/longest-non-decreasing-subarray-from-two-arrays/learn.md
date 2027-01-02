## Pattern

Dynamic programming over a small choice: at each position, keep the best result for each way the position can end.

## Key insight

The next value only looks at the value just before it. So for each of the two values at a position, only the longest run ending on it matters.

## Questions that lead there

1. Show `question`. What do we choose at each index, and what are we trying to make long?
2. How would you find the answer with no cleverness at all? Show `every-choice`, then step through it.
3. What happens to the number of ways when one more index is added?
4. Show `same-end` up to the three runs. They end on the same value. What is different about them?
5. Show the next value. Which of the three runs can it follow? Does it matter how each run began?
6. So which of the three do we need to remember? Show what can be forgotten.
7. How many lengths is that for one position?
8. Show `walk` at its start. Why are both lengths in the first column 1?
9. Which values could come just before the 4 at index 1? Step through `walk`, and ask for each length before it appears.
10. What if neither value before can lead into it?
11. The last column holds two 2s. Why isn't the answer 2?

## Traps

- **Staying in one array.** Extending a run only from the same array misses every switch. Let them run `example-4`, where the best run moves from the first array to the second.
- **Always taking the smaller value that fits.** Ask: "Could a run that starts one place later be longer?" Let them run `trap-greedy-min`.
- **Treating equal values as a break.** The run may stay level. Let them run `all-equal-both`.
- **Replacing the first length too early.** The second new length still needs both old ones. Let them run `pair-far-apart`.
- **Returning the last lengths.** The best run can stop before the end. Let them run `example-4`.

## Prerequisites

- Arrays and a single pass over them.
- Finding the longest non-decreasing run in one array.
