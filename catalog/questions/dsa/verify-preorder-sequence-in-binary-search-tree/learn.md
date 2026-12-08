## Pattern

Checking a sequence against a rule that tightens as you go, by keeping just enough history to know the current limit.

## Key insight

In a preorder listing, a new number that is bigger than an earlier one closes that earlier number's left side. After that, nothing may go below the last number closed. Keep that limit as a floor and the check takes one pass.

## Questions that lead there

1. Which number is the root, and how do you know where its left side ends?
2. What is true of the numbers in the right side, compared with the root?
3. Once the listing goes up past a number, what happens to that number's left side?
4. Can a number later in the list be smaller than a number whose left side has closed?
5. So what single value must every new number stay above?
6. How does that value change as you walk, and how do you find the new value when it changes?

## Traps

- **Forgetting the floor.** Ask what limits the later numbers once a side is closed. Let them run `floor-trap`.
- **Checking only the top split.** Ask whether the left side is itself a valid listing. Let them run `top-split-trap`.
- **Rejecting any drop.** Ask whether a listing has to keep going up. Let them run `drop-trap`.

## Prerequisites

- What a binary search tree is, and the preorder order of visits.
- Stacks, and popping while a condition holds.
