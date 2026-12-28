## Pattern

A fixed sum plus one choice: add up what every item costs in the usual way, then find the single swap that changes the sum for the best.

## Key insight

Going first changes only one thing about a nut: its trip out starts at the squirrel instead of the tree. So the total is all the round trips plus one nut's change, and the lowest change wins.

## Questions that lead there

1. Show `question`. With no walls, how many steps is it from one cell to another?
2. The squirrel stands at the tree and one nut is 5 steps away. What does that nut cost?
3. Which nut doesn't cost a round trip from the tree, and what does it cost?
4. Does the order of the nuts after the first one matter?
5. So how would you find the answer with no cleverness? Show `every-first-nut`, then step through it.
6. Look down the column for nut A. Where does its number change, and why only there?
7. How much of each row are we adding up again and again?
8. Going first, which half of a nut's round trip changes, and by how much?
9. How can one pass over the nuts give both numbers we need? Show `one-pass`, then step through it.
10. What if every nut's change is above 0? Do we still have to add one?

## Traps

- **Starting with the nut nearest the squirrel.** Ask: "How far was that nut from the tree anyway?" Let them run `nearest-nut-trap`: it gives 19, and the answer is 17.
- **Starting the lowest change at 0.** Ask: "Can the squirrel skip its first walk when it is long?" Let them run `squirrel-beside-tree`: it gives 2, and the answer is 3.
- **Adding the walk on top of all the round trips.** The first nut has no trip out from the tree. Let them run `example-1`: it gives 19, and the answer is 14.
- **Counting only the round trips.** Ask where the squirrel starts. Let them run `example-1`: it gives 16, and the answer is 14.

## Prerequisites

- Distance on a grid as the gap in rows plus the gap in columns.
- Keeping a running sum and a running lowest value in one pass.
