## Pattern

One pass from the left and one from the right store a run length for every position. A last pass joins the two runs around each changed value.

## Key insight

Once you choose the value to change, only two runs touch it: the one just before it and the one just after it. They join when an integer fits strictly between the two neighbours, so the neighbours must be at least 2 apart. If they are closer, the changed value extends only the longer run.

## Questions that lead there

1. Show `question`. Which value would you change, and to what?
2. How would you find the answer with no cleverness at all? Show `every-try`, then step through it.
3. In the third step the kept values rise, and the try still fails. What is missing?
4. Which values did the slow way read again and again?
5. Show `room` and stop at the first row. If you change the 9, which values on its left can stay? Which on its right?
6. What must be true of the two neighbours before both sides can stay? Step on to see one row with room and one without.
7. When there is no room, what is the best you can still do?
8. Which two lengths would you like to know at every position? Show `runs`, then step through it.
9. Show `walk`, then step through it. Before each step, ask whether the two runs can join.
10. What happens when the changed value is the first or the last of the subarray? Is there always room?

## Traps

- **Joining neighbours that are 1 apart.** Ask which integer is strictly between 2 and 3. Let them run `gap-trap`.
- **Counting the places where the values fail to rise.** Ask whether one such place always means one change can repair it. Let them run `window-trap`.
- **Trying only the join.** When the runs can't join, the changed value still extends one of them. Let them run `all-equal`.
- **Starting the best at 0 and adding only a neighbour's run.** Ask what the answer is for one value, which has no neighbours. Let them run `single`.

## Prerequisites

- A single pass over an array.
- Keeping a running count, and starting it again when a run ends.
