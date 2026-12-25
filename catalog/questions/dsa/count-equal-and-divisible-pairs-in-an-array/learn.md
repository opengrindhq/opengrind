## Pattern

Brute force over every pair of positions, with one rule about the values and one about the positions.

## Key insight

A pair counts only when it passes both rules: the values are equal, and the product of the positions leaves remainder 0 when divided by `k`. With at most 100 values there are at most 4,950 pairs, so each one can be tested directly.

## Questions that lead there

1. Show `question`. What two rules must a pair pass before it counts?
2. Which rule looks at the values, and which looks at the positions?
3. How many pairs of positions does a list of 100 values have? Is that too many to try?
4. How do you pick two positions so that no pair comes up twice?
5. Show `both-rules` at its start. What is one blank cell of the grid, and what will be written in it?
6. Step through `both-rules` until positions 1 and 3 come up. Both hold 2, so why does the cell turn red?
7. Look along the top row. What is every product there, and which rule still matters?
8. How do you know at the last step that no pair was missed?
9. Show `gap-instead`, then step through it. Which two pairs does this version lose, and why?
10. What does this cost for `n` values, in time and in space?

## Traps

- **Forgetting the product rule.** Ask: "Are equal values enough?" Let them run `two-equal-no-multiple`.
- **Using the gap in place of the product.** Ask: "Which number does the rule divide, the gap or the product?" Let them run `gap-trap`.
- **Pairing a position with itself.** Ask: "How many pairs does a list of one value have?" Let them run `single-entry`.

## Prerequisites

- Nested loops, where the inner loop starts after the outer one.
- Remainders, and why 0 is a multiple of every number.
