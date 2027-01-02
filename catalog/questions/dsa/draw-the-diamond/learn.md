## Pattern

Simulation on a grid: turn a shape into a rule that one character can answer from its own position.

## Key insight

Along an edge of the diamond, a step down and a step sideways cancel out. So `dy + dx` is `s - 1` on the whole border, smaller inside and larger outside.

## Questions that lead there

1. Show `question`. How many lines does this case give, and how long is each one?
2. How would you draw one diamond by hand? Show `outline`, then step through it.
3. In the upper half, where do the two slashes of each line go? And in the lower half?
4. What has to be added to each formula when the cell isn't the first one on the page?
5. Which of those formulas would you worry about getting wrong?
6. Show the first part of `totals`. Follow the purple border one step down. What happens to `dy`, and what happens to `dx`?
7. So what is true of their sum on the border? And inside, and outside? Show the characters.
8. Two border characters can have the same sum and different slashes. What picks the slash?
9. Show `row-by-row`. Before each step, ask where the border falls on this line, given its `dy`.
10. Now put a second cell to the right. Which of `dy`, `dx` and `d` change for it?

## Traps

- **Swapping the two counts.** Ask: "Which number says how many lines there are?" Show the swapped picture, and let them run `tall-strip`. `example-1` doesn't catch it, because its counts are equal.
- **One middle row in place of two.** The size is even, so there are two middle rows, both with `dy = 0`. Using `abs(i - s)` for every row pushes the diamond down. Let them run `example-1`.
- **The same slashes in both halves.** The lower half has `\` on the left. Let them run `min-cell`.
- **Taking the larger distance, not the sum.** That makes squares. It passes at size 1, so let them run `example-4`.
- **A cell only s wide.** A cell is `2 * s` wide and tall. Let them run `min-cell`.

## Prerequisites

- Nested loops and building a string.
- Writing a backslash in code, which takes two characters in the source: `"\\"`.
