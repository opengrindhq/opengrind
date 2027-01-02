## Pattern

Backtracking with pruning: make one forced move at a time, try each choice for it, and drop a branch that can't win.

## Key insight

The lowest empty cell, leftmost if several are level, must be the bottom-left corner of its square. Only the size is open. And a branch that already holds as many squares as the best answer can be dropped.

## Questions that lead there

1. Show `question`. What would you try first?
2. Place the biggest square that fits, again and again, on 5 rows by 6 columns. How many squares is that? Show `two-fills`, then its second filling.
3. So we have to try more than one size. What goes wrong if we also try every place?
4. Show `forced-corner`. Some square must cover the marked cell. Which cell of that square can it be?
5. Then what is left to choose? Show the sizes that fit.
6. Place one size, fill the rest the same way, come back for the next size. When does a branch end? Show `every-tiling`, then step through it.
7. Once a filling with three squares is known, what can you say about a branch that already holds three?
8. Which size should we try first, to find a good answer soon?
9. We always fill from the lowest gap. What is the least we need to remember about the filled cells? Show `stop-early`, then step through it.
10. Why can't a dropped branch hide a better answer?

## Traps

- **Keeping only the biggest square.** Ask: "Is the biggest square always the right start?" Let them run `greedy-trap`: it gives 6, and 5 is possible.
- **Cutting the rectangle in two.** Ask whether a straight line must separate the squares. Let them run `thirteen-eleven`: straight cuts give 8, and 6 is possible.
- **Not lowering the heights again.** The next size is then tried on top of the last one. Let them run `greedy-trap`.
- **Starting the fewest at 0.** Every branch is dropped at once and the answer is 0. Let them run `example-1`.

## Prerequisites

- Recursion, and undoing a change after a call returns.
- Reading a grid by row and column.
