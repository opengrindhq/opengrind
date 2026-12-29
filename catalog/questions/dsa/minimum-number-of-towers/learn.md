## Pattern

A greedy rule on a list that stays in order: put each cube on the smallest top that is still larger, and find that top with a binary search.

## Key insight

Using the smallest top that fits keeps the larger tops free for larger cubes. It also keeps the tops in order from left to right, so a binary search finds the right tower.

## Questions that lead there

1. Show `question`. Which cubes can share a tower? Can 1, 2 and 3 share one, in the order they come?
2. A cube arrives and no top is larger than it. Is there any choice?
3. Tops 3 and 8 are open, and cube 2 arrives. What are the open tops after each choice? Which pair would you rather have?
4. So what is the rule? Show `tightest`, then step through it. Before each step, ask which tops are green and where the cube lands.
5. What if cube 2 goes on the 8 instead? Show `roomiest`, then step through it. Which cube pays for that choice?
6. Go back to the last step of `tightest`. The blue cubes are 2, 4 and 4. Could any method put two of them in one tower? What does that say about the answer?
7. Read the tops from left to right at each step. What do you notice? Why does placing a cube keep it that way?
8. What does that order let you do faster? Show `tops-only`, then step through it. Before each step, ask which top the search looks at first, and what it can then skip.
9. Do we need the cubes under the tops at all?

## Traps

- **Letting a cube sit on an equal one.** Ask whether a 2 can go on a 2, and which top the search should stop at. Let them run `equal-cubes-trap`.
- **Using the largest top that fits.** Ask which cubes could still be placed afterwards. Show roomiest and step through it. Let them run `example-4`.
- **Sorting the cubes first.** Ask whether we may choose the order the cubes arrive in. Let them run `example-1`.
- **Returning the last top.** Ask what the number of tops means, and what the last top means. Let them run `example-3`.

## Prerequisites

- Lists, and a loop inside a loop.
- Binary search for the first item larger than a value, in a list that is in order.
