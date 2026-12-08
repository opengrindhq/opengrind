## Pattern

Two running totals that move in opposite directions, and one question: when do they meet?

## Key insight

Both totals have a formula in x and n. Setting them equal removes x almost completely, and what is left is a fact about the grand total from 1 to n alone. That fact is easy to check.

## Questions that lead there

1. For n equal to 6, write the left total and the right total for each x. What happens to each as x grows?
2. Does the x belong to the left total, the right total, or both? Check the statement.
3. If you add the left and right totals, what do you get, and what does x appear as?
4. Once the two sides are equal, is there any value of x left that you have not tied down?
5. What kind of number must the grand total be for some x to satisfy the condition?

## Traps

- **Stopping at the first big left total.** Ask: "Are the two totals equal at that x, or only past each other?" Let them run `overshoot-trap`.
- **Leaving x out of the right total.** Ask whether the statement counts x on both sides. Let them run `excluded-x-trap`.
- **The smallest n.** Ask what the two totals are when n is 1, and whether x can be anything else. Let them run `one-entry`.

## Prerequisites

- Sums of consecutive whole numbers.
- Solving a simple equation in one unknown.
- Whole-number roots and rounding.
