## Pattern

Change the numbering to one where the parent rule is simple, take the step there, then change back.

## Key insight

Every spot has a label and a plain number, the one it would have if all rows ran left to right. In the plain tree a parent is half its child, rounded down. In an even row the two numbers add up to the row's first label plus its last, so one subtraction swaps them.

## Questions that lead there

1. Show `question`. Which label is the parent of 10? Which label is the parent of 6?
2. Would half of 10 have found that parent?
3. Suppose every row ran left to right. What would the children of number 6 be? So how do you get from a child to its parent?
4. Show `mirror` with only the labels. If row 4 were numbered from left to right like the others, what number would label 10's spot have?
5. Show the plain numbers, then the sums. Why is the sum the same in every column?
6. So how do you turn a label in row 4 into its plain number? And how do you turn it back?
7. Which rows need no change at all?
8. Show `climb`, then step through it. Before each step, ask for the plain number, its half, and the label found there.
9. How can you tell a label's row without building the tree?
10. What if you forget to turn the parent's number back into a label? Show `one-flip`, then step through it.
11. In what order were the labels collected, and what is left to do?

## Traps

- **Halving the label itself.** It gives 1, 2, 5, 10 on `example-1`. Ask: "Is there a line from 5 to 10 in the picture?"
- **Forgetting to turn the parent back into a label.** Let them run `row-three-sixth-label`. Ask: "Is that number a label or a plain number?"
- **Forgetting to turn the starting label into a plain number.** It gives 1, 3, 5, 10 on `example-1`. Ask which way row 4 runs.
- **Using the child's row ends for the parent.** Each row has its own sum. On `example-1` the climb goes from 6 to 8, back down in row 4, and never ends. Ask which row the number belongs to now.
- **Returning the path from the bottom up.** Let them run `example-3`, where it gives 3, 1. Ask where the path should start.

## Prerequisites

- Binary trees: root, parent, child and row.
- Powers of two, and how many binary digits a number has.
- Whole-number division that rounds down.
