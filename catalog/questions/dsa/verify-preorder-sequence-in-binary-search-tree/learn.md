## Pattern

A monotonic stack: each new number takes the smaller ones off the top, and the last one taken off sets a limit for everything after it.

## Key insight

A listing finishes a node's left side before it starts the right side. So once a bigger number comes, nothing smaller than the closed number can follow. The largest closed number, the floor, is the only limit to check.

## Questions that lead there

1. Show `question`. In what order does a preorder listing write the root and its two sides?
2. Given only the list, which number is the root, and where does its right side start?
3. How would you check the whole list that way? Show `split`, then step through it.
4. How many reads does it take in all when the list only falls, for 10,000 numbers?
5. Now read the list once and place each number. Show `placing`, and stop when 7 arrives. Which left sides are over?
6. Step on to the end. Where would 4 have to go, and why can't it go there?
7. Many numbers may be closed. Which one of them is enough to check a new number against?
8. How do you find every open number that a new number closes? Show `floor`, then step through it.
9. Why is the last number taken off the stack always the new floor?

## Traps

- **Forgetting the floor.** Ask what limits the numbers after a left side is over. Let them run `floor-trap`.
- **Checking only the top split.** Ask whether the left side is itself a valid listing. Let them run `top-split-trap`.
- **Rejecting any drop.** Ask what a smaller number after a bigger one means in the tree. Let them run `drop-trap`.
- **Taking off only one number.** Ask how many left sides one big number can end. Let them run `example-2`.

## Prerequisites

- What a binary search tree is, and the preorder order of visits.
- Stacks, and popping while a condition holds.
