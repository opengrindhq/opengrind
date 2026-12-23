## Pattern

Work out the best answer for each position from the best answers just before it. This is dynamic programming along a line.

## Key insight

You can arrive at a step only from one step below or two below. So the least total to stand on it is the smaller of two sums, each a total already worked out plus that step's fee. Those two totals are all you ever need to keep.

## Questions that lead there

1. Show `question`. Where may you begin, and what does beginning cost? When is a step's fee paid?
2. What if you always move to the cheaper of the next two steps? Show `cheaper-step`, then step through it. Which fee was wasted?
3. How would you be sure to find the best route with no cleverness? How many routes would that be on a tall staircase?
4. Look at how you arrive. Which steps can you be on just before step 4?
5. Say you know the least total to stand on each of those two. What do you add to each, and which sum do you keep?
6. Which totals do you know before doing any work?
7. Show `every-total`, then step through it. At each step, ask for the two sums before showing the box fill.
8. Follow the arrows back from the top. Which fees were paid?
9. Which older totals does a new box read? Show `two-totals`, then step through it. Why can the orange total be let go?
10. When the two names move up, which one has to be updated first?

## Traps

- **Starting only on step 0.** Ask: "Where may you begin?" Let them run `start-on-step-one`.
- **Moving one step at a time.** Ask: "What does a move of two steps save?" Let them run `one-at-a-time-trap`.
- **Always taking the cheaper next step.** Ask whether a cheap step you could jump over is worth paying for. Let them run `cheaper-now-trap`.
- **Stopping on the last step.** Ask: "Is the last step the top?" Let them run `two-steps`, and ask what comes back if the loop stops at the last step.

## Prerequisites

- Arrays and a single pass over them.
- A loop that carries two values from one pass to the next.
