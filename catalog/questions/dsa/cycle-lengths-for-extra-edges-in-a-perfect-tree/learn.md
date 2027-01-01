## Pattern

Climb from two nodes to where their paths meet, using the labels to find each parent.

## Key insight

A node above another always has a smaller label. So the larger of two labels is never above the other, and the path must go up from it.

## Questions that lead there

1. Show `question`. The cycle has the extra edge and what else?
2. The tree can have a billion nodes. Given only the label 9, how do you find its parent?
3. Can a node ever have a larger label than one below it?
4. So with the labels 9 and 5, could 9 be above 5? What does that say about the path's first edge?
5. What is left to solve after that one climb? Show `climb`, then step through it.
6. When do you stop, and what do you add to the count?
7. How many climbs can one query take when `n` is 30?
8. Now write the labels in binary. What does going left do to the digits, and going right? Show `routes` up to the labels.
9. Read 1001 as directions from the root. Where does it lead? Show the two routes, then ask where they split.
10. How can you find the shared digits without a loop? Show `split`, then step through it.

## Traps

- **Taking the smaller label as the meeting node.** Ask whether 6 is on the way from 9 to the root. Let them run `trap-smaller-not-ancestor`.
- **Moving both labels up together.** They start on different levels, so they pass the meeting node. Let them run `trap-smaller-not-ancestor`.
- **Returning the path, not the cycle.** The extra edge counts too. Let them run `min-size-root-child`, where the answer is 2.
- **Comparing the binary digits before the labels are the same length.** Let them run `trap-smaller-not-ancestor`.

## Prerequisites

- Binary trees, parents and levels.
- Writing a number in binary, and what a right shift does.
- XOR, for the second approach only.
