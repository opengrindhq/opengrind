## Pattern

Interval dynamic programming. Solve every run of neighbouring keys, shortest first. Build each longer run from a root and two shorter runs.

## Key insight

Putting a root on top moves each side down one level as a whole. That adds every count of the run once, whichever key is the root. So a run costs the sum of its counts plus the cheapest left and right sides, and each side is a smaller question of its own.

## Questions that lead there

1. Show `question`. What does this tree cost? Can you find a cheaper one?
2. If you fix one key as the root, which keys go left and which go right? Could the left side ever skip a key?
3. Show `one-level-down` with only the first stage. What does this small tree cost, and why does one count appear twice?
4. Now put it under a root. Which cells are new? Step to the end.
5. Does that new row depend on which key is the root?
6. How would you find the best root with no cleverness at all? Show `every-root`, then step through it.
7. At the last step, which runs were worked out more than once? How many different runs can 200 keys have?
8. Which runs can you solve first? Show `runs`, then step through it. Before each step, ask which two cells will be read.
9. Would putting the heaviest key on top always work? Show `heaviest-first`, then step through it. Which keys paid for it?

## Traps

- **Picking the heaviest key as root.** Ask: "Where do all the other keys go if the heaviest key is at one end?" Let them run `heaviest-root-trap`.
- **Picking the middle key as root.** Ask what the search counts say about the shape. Let them run `median-root-trap`.
- **Forgetting the sum of the counts.** Ask: "How much deeper does each side go under a root?" Let them run `two-keys`.
- **Never trying a key at the end of a run as root.** Its missing side is empty and costs 0. Ask: "Which key is on top when only the last one is ever searched?" Let them run `heavy-last`.
- **Filling the grid row by row from the top.** Ask which rows a run's right side is read from. Let them run `example-1`.

## Prerequisites

- Binary search trees, and what a level means in a tree.
- Recursion that tries every choice.
- Filling a grid of answers from small cases to large ones.
- Prefix sums, so the sum of any run takes one subtraction.
