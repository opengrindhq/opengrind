## Pattern

Count from the leaves up: each node's count is its own part plus its children's counts. The lowest node with a full count is the answer.

## Key insight

A node has every listed node beneath it exactly when its count equals the number of listed nodes. The nodes with a full count form one path down from the root. If children are counted before their parents, the first full count is the lowest.

## Questions that lead there

1. Show `question`. Which nodes have all three listed nodes beneath them? Which of those is the lowest?
2. Can a listed node be the answer? What does "beneath itself" say about it?
3. How would you answer with no cleverness at all? What does each search read again?
4. You know how many listed nodes are beneath each child. What else do you need for the parent's count?
5. So which has to be counted first, a parent or its children?
6. How could you put all the nodes in an order that never has a child before its parent? Show `line-up`, then step through it.
7. How do you read that line so that children come first?
8. Show `count-up` and step through it. Before each step, what will the count be?
9. The root's count is full too. Why is it not the answer?
10. Could two nodes on different branches both have a full count?
11. Now a third listed node is on the other side. Show `third-elsewhere`, then step through it. Why is the node above the first two not enough?
12. What does it cost, in time and in space?

## Traps

- **Looking at only two of the listed nodes.** Ask: "Where could the third one be?" Let them run `three-spread`.
- **Leaving the node itself out of its count.** Ask: "If a listed node has all the others beneath it, which node is the answer?" Let them run `self-trap`.
- **Climbing from each listed node's parent.** It makes the same mistake from the other end: the climb never looks at the listed node. Let them run `self-trap` too.
- **Taking the first full count from the root down.** Ask: "Whose count is always full?" Let them run `example-1`.

## Prerequisites

- Reading a binary tree node's value and its left and right children.
- Breadth-first order: visiting a tree level by level.
- Looking up a value in a hash set and a hash map.
