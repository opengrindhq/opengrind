## Pattern

Match two strings from the left, where a star gives a choice: skip its piece, or let it take one more letter.

## Key insight

At a star, the pattern piece in front of it can match zero letters or one more. Both choices lead to a smaller question about the rest of the text and the rest of the pattern. Because many paths of choices reach the same pair of positions, remembering each pair's answer keeps the work small.

## Questions that lead there

1. Take the pattern `a*b` and the text `b`. What can the star do?
2. Now take `a*a` and the text `aaa`. How many letters can the star take, and must it take all of them?
3. How many different pairs of positions, one in the text and one in the pattern, can you reach?
4. If two paths of choices reach the same pair, do they need to be worked out twice?
5. Which pairs does a cell depend on? Can you fill them before the cell?

## Traps

- **Star that must match nothing.** Ask: "What if the letter before the star never appears in the text?" Let them run `star-zero-copies`.
- **Greedy star.** Ask: "If the star eats every a, what is left for the last a in the pattern?" Let them run `star-needs-backtrack`.
- **Stopping at the end of the pattern.** Ask: "The pattern is used up. Is the text?" Let them run `text-left-over`.

## Prerequisites

- Recursion and the idea of a subproblem.
- Two-dimensional arrays of booleans.
- Reasoning about the cost of repeated work.
