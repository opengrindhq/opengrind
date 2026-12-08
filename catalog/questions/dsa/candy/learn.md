## Pattern

A row where each item must beat its neighbors, solved by fixing one side at a time and then combining the two answers.

## Key insight

Each child's count depends on its left side and on its right side, and the two sides can be handled separately. Walk left to right to satisfy the rule with the left neighbor, walk right to left to satisfy the rule with the right neighbor, and keep the larger count for each child. Taking the larger count is the one step that makes both rules hold at once.

## Questions that lead there

1. For one child, which neighbors can force it to hold more candy, and in which direction?
2. If a row only rises, what does one pass from the left give you?
3. What happens to a falling run when you only look left?
4. Why can't one pass handle both sides of a child?
5. When you do the second pass, what must you be careful not to undo?
6. Why is taking the larger count the smallest answer that still works?

## Traps

- **A falling run.** Ask: "Who makes the child on the left of a falling run hold more candy?" Let them run `strict-fall` on a plan that checks only the left neighbor.
- **The overwrite.** Ask: "Can a count go down in the second pass?" Let them run `peak-then-drop` on a plan that overwrites the first pass.

## Prerequisites

- Arrays and passing over them from both ends.
- Greedy choices and why a locally forced choice is safe to keep.
