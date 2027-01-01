## Pattern

Simulation with a visited set: follow the instructions one at a time, and mark each index as it runs.

## Key insight

The only thing to remember is which indices have run. One mark at each index answers that in one look, and each index runs at most once, so the whole run takes at most n steps.

## Questions that lead there

1. Show `question`. Start at index 0 and follow the run by hand. What is the score when it ends?
2. What are the two ways a run can end?
3. Which of the two can you see from `i` alone? What do you need to know for the other?
4. Say you keep a list of the indices that ran. What do you do before running the next one? Show `read-the-list`, then step through it.
5. Look at the rows of the grid. What happens to them as the run gets longer? How many looks is that for 100,000 adds?
6. There are only n indices. How could you find out if one has run with a single look?
7. Show `mark-and-go` and step to the jump from index 5. It goes back. Should the run stop there?
8. Step to the end. Why does this jump back end the run when the last one didn't?
9. Show `off-the-end`. In what other direction could a jump leave the arrays?
10. What is the most passes the loop can make, and why?

## Traps

- **Checking only the far end.** Ask: "Where does a jump of -1 from index 0 land?" Let them run `jump-before-start`.
- **Stopping at every jump back.** Ask whether every index behind has already run. Let them run `example-4`.
- **Adding the value of a jump to the score.** Ask what a jump does to the score. Let them run `example-1`.
- **Never checking for a repeat.** The loop never ends. Ask where the last jump of `example-2` lands, and what happens after that.

## Prerequisites

- Arrays and reading a value by its index.
- A loop that ends on a condition, not after a fixed count.
