## Pattern

Binary search for an edge, not for a value. In a sorted list, a yes-or-no question whose answer changes once can be settled by halving.

## Key insight

Ask "is this value greater than `x`?" along the sorted list. The answers go from no to yes once. So one look at the middle settles a whole side, and the first yes is the answer.

## Questions that lead there

1. Show `question`. Which position do we want, and why isn't it the first 4?
2. What would you do with no cleverness at all? Show `scan`, then step through it. How many answers does one look rule out?
3. How many looks could that take for 100,000 values?
4. Show `one-change` with the list only. Say "greater" or "not greater" for each value. How many times does your answer change?
5. Show the two colours, then the first blue. If I tell you one cell is orange, what else do you know? And if it is blue?
6. So which cell should we look at first? Show `halve`, then step through it.
7. The middle is blue. Can we cross out its own position too? And when it is orange?
8. When do we know the search is over?
9. What should we return if no value is greater? Show `past-end`, then step through it. Why does high start one past the end?

## Traps

- **Treating equal as greater.** Ask: "Is 2 greater than 2? Which way should that look send you?" Let them run `duplicate-target`.
- **Starting high at the last index.** Ask which answer the search could then never return. Let them run `none-greater`.
- **Moving high past the middle.** Ask: "The middle is greater than x. Could it be the very first one?" Let them run `example-4`.
- **Moving low only to the middle.** Ask what happens when low and high are next to each other and the middle is orange. The range stops shrinking, and the loop never ends. Let them trace `example-4`.

## Prerequisites

- Sorted lists, and what the order promises.
- Integer division, for a middle that is rounded down.
- A loop that ends when two positions meet.
