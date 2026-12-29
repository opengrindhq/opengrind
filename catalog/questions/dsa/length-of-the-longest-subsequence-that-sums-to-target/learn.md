## Pattern

0/1 knapsack: dynamic programming over totals, where each box keeps the most picks and each value is used at most once.

## Key insight

For the values still to come, only the total so far and its number of picks matter. So keep one number for each total: the most picks that make it. A new value either stays out, or adds one pick to the total that is smaller by its size.

## Questions that lead there

1. Show `question`. Can you find one way to make the target? Is there one with more picks?
2. How would you try every way to pick? Show `choices`, then step through it to the first green row.
3. Can we stop at the first green row? Step on to the second one.
4. How many rows would 1,000 positions need?
5. Two different picks reach the same total. Which one would you rather keep, and why is it safe to forget the other?
6. So what do we need to remember for each total? Show `counts` at its start. What does -1 mean, and why isn't it 0?
7. A new value can stay out or be picked. Where does each choice read its count? Step through `counts`.
8. At the last step, what are the two choices for the target, and which wins?
9. The new row reads only the old one. Could a single row do? Which totals should we visit first? Let them guess, then step through `up`, then `down`.
10. How much work is that for 1,000 values and a target of 1,000?

## Traps

- **Visiting the totals from small to large.** Ask which value filled the box they just read. Step through the picture that goes up, then let them run `reuse-trap-pair`.
- **Starting every total at 0.** Then a total nothing makes looks like one that needs no picks. Let them run `single-miss`.
- **Stopping the inner loop one short, before the total equal to the value.** Ask whether one value can be the whole answer. Let them run `single-hit`.
- **Taking the smallest values first.** Ask whether small values can use up room that a needed large value must have. Let them run `wide-gaps`.
- **Returning the first match.** Ask whether the first way found is always the longest. Let them run `example-4`.

## Prerequisites

- Lists and nested loops.
- Trying two choices for each item: in or out.
- Keeping a running best with a maximum.
