## Pattern

A segment tree: a summary for each stretch of the line, joined from two smaller stretches, so an update touches one path and a check joins a few nodes.

## Key insight

A piece lies inside the left half, inside the right half, or across the cut. Keep each half's first obstacle, last obstacle and widest piece. The piece across the cut is the right half's first minus the left half's last, so two halves join in one step.

## Questions that lead there

1. Show `question`. A block may not cross an obstacle. So where on the line can it sit?
2. Which one number about the free pieces decides the answer to a check?
3. How would you find that number with no cleverness? Show `measure-again`, then step through it.
4. Look at the last two checks. What was done twice?
5. How much work is that with 50,000 obstacles and 100,000 checks?
6. Cut the line in two. Show `join` up to the pieces inside each half. If you know the widest piece inside each half, which piece could you still miss?
7. What must each half remember so you can measure that piece? Show the rest of `join`.
8. One obstacle is added. Which stretches change? Show `add`, then step through it.
9. Why does the widest piece at the top get smaller, and why is it worked out again from the two halves?
10. A check stops at `x`, in the middle of the line. Why can't you read the top node? Show `check`, then step through it.
11. What is left to measure after the last node?

## Traps

- **Leaving out the piece that ends at x.** Ask: "After the last obstacle, how much room is left?" Let them run `last-gap-trap`.
- **Reading the top node for every check.** Its widest piece may reach past x. Let them run `obstacle-past-x`.
- **Keeping the old widest piece when an obstacle arrives.** A new obstacle can cut it. Ask what the widest piece was before and after. Let them run `unsorted-obstacles`.
- **Forgetting that 0 ends a piece.** With no obstacle at 0, the first piece is never measured. Let them run `far-obstacles`.

## Prerequisites

- Arrays, and a binary tree stored in an array, where node `i` has children `2i` and `2i + 1`.
- Joining two partial answers into one, as in merge sort.
