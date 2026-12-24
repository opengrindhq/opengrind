## Pattern

Split and repeat: find the root, cut both lists into a left side and a right side, and do the same to each side.

## Key insight

The value after the root in preorder can always be taken as the root of the left side. In postorder a side ends with its own root, so that value's place there says how many values the left side holds.

## Questions that lead there

1. Show `question`. Which value must be the root, and how does each list show it?
2. Which value comes right after the root in preorder? Which side does preorder go to next?
3. Find that value in postorder. Where does a side's own root sit in that list?
4. So how many values does the left side hold, and what is left for the right?
5. What is each side now? Show `pieces`, then step through it.
6. In the piece with root 4, could 5 hang on the right instead? Would either list change?
7. What does each cut cost? What happens on a tree that is one long chain?
8. How could you find a value's postorder position without searching?
9. If nothing is copied, which three numbers describe a piece?
10. For a piece that doesn't start at 0, how do you turn a position into a size? Show `ranges`, then step through it.

## Traps

- **Leaving the left root out of its own side.** Ask: "How many values are in a side that ends at position 0?" Let them run `full-three`.
- **Only building left children.** Ask: "Where do the values of the right side go?" Let them run `both-sides-trap`.
- **Using a position as a size.** Ask: "Where does this piece start in postorder?" Let them run `example-1`.
- **Looking for a left root in a leaf.** Ask: "What comes after the root when the piece holds one value?" Let them run `one-node`.

## Prerequisites

- What preorder and postorder list, and in what order.
- A function that calls itself on smaller pieces.
- Maps from a value to its position.
