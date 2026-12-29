## Pattern

One pass that keeps the best start so far, a running maximum over the starts that have room.

## Key insight

No value repeats, so two windows always differ at their first spot. The window that opens with the largest number wins, as long as the whole window fits.

## Questions that lead there

1. Show `question`. How many windows of 3 does this row have, and where does the last one start?
2. How do you decide which of two windows is bigger?
3. How would you find the biggest window with no cleverness at all? Show `copy-each`, then step through it.
4. How many numbers get copied when the row has 100,000 numbers and k is 50,000?
5. Look back at the comparisons in that picture. At which spot did each one end?
6. Could two windows ever tie at that spot? What does the statement promise about the values?
7. So how much of each window do you need to read? Show `first-numbers`, then step through it.
8. The 9 is the largest number in that row. Why does no window start there?
9. What if we went to the 9 first, then stepped back until a window fits? Show `step-back`, then step through it.

## Traps

- **Stepping back from the largest number.** Ask: "What do we know about the window we land on?" Let them run `late-max-trap`.
- **Stopping one start early.** Ask which start is the last with room for k numbers. Let them run `rising-row`.
- **Scanning every position.** A start too near the end gives a short window. Let them run `two-values`.
- **Picking the largest sum.** Ask whether the rule ever adds the numbers up. Let them run `wide-spread`.

## Prerequisites

- Arrays, and copying part of one.
- Finding the largest value in one pass.
