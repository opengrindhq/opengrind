## Pattern

Compute every subtree's height from the leaves up, then pass each node its answer from the root down.

## Key insight

A node that stays when a parent is cut also stays when only its child is cut. So a child's answer is the larger of its parent's answer and one new sum: how deep the parent still reaches, by itself or through its other side.

## Questions that lead there

1. Show `question`. Which nodes go, and how tall is what stays?
2. How would you answer one query with no cleverness? Show `measure-again`, then step through it.
3. With 10,000 queries on 100,000 nodes, how many visits is that?
4. Pick any node that stays. Going up from it, where do you meet the path from the root to the cut node?
5. At one ancestor, what do you need to know about its other side to say how deep it goes? What if there is no other side?
6. Show `climb`, then step through it. For the cut at 4, which ancestor gives the answer?
7. Compare the climbs from 8 and from 9. Which sums were done twice?
8. If the parent already has its answer, what is left to work out for the child?
9. Which order lets every parent go before its children? Show `hand-down`, then step through it.
10. At node 4, why does the number from above win? At node 6, why does it lose?

## Traps

- **Looking only at the parent.** Ask: "Can a side higher up reach deeper?" Let them run `grand-branch`.
- **Dropping the height by one.** Ask: "Once the longest side is cut, how long is the next one?" Let them run `chain-with-branch`.
- **Leaving out the link to the other side.** The other child sits one level below the parent. Ask them to count the links by hand, then run `example-1`.

## Prerequisites

- Depth and height of a node in a binary tree, and the difference between them.
- Visiting a tree level by level, so a parent comes before its children.
