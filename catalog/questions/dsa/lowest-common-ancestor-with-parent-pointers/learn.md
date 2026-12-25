## Pattern

Two climbs that join and share every node above the join. Find the join, as with two linked lists that run into the same nodes.

## Key insight

The answer is the lowest node on both climbs. Two pointers moving up together reach it on the same move only if both have the same number of moves to make. Either count the depths and move the deeper node first, or let each pointer make both climbs, in opposite orders.

## Questions that lead there

1. Show `question`. With no root to start from, what can you do from `p` alone? Which nodes do you pass from `p`, and which from `q`?
2. Which nodes are on both climbs, and which of them is the answer?
3. How would you find it with no memory at all? Show `every-node`, then step through it.
4. Look at the row in that picture. Which moves are made again and again? What would you keep to avoid that?
5. Show `remember`, then step through it. Why is `p` itself kept?
6. What does the set cost? To do without it, which node would you move up?
7. Would the node numbers tell you? Show `larger-number`, then step through it.
8. What if both move up together? Before showing `in-step`, count the moves from each node to node 1. Then step through it.
9. What would you need to know before moving, so they don't miss each other? Show `count-first`, then step through it.
10. Why can't the deeper node go past the answer while it moves alone?
11. Could both have the same number of moves to make without counting? What could a pointer do after it goes past the root? Show `two-rounds`, then step through it.
12. Count the moves each pointer makes before the last column. Why must they match on every tree?

## Traps

- **Trusting the node numbers.** Ask: "Is the root always node 0 here?" Let them run `parent-numbered-higher`.
- **Moving both up together from different depths.** Ask: "Which of them reaches the shared node first?" Let them run `depth-gap`.
- **Leaving p out of its own climb.** The set starts at p's parent, so when p sits above q it is never found. Ask: "Can p itself be the answer?" Let them run `p-is-parent`.
- **Climbing with recursion.** A depth helper that calls itself goes as deep as the tree. Ask: "How tall can a tree of a hundred thousand nodes be?" Then ask them to write it as a loop.

## Prerequisites

- A tree stored as a list of parents, and climbing it with a loop.
- Looking up a value in a set.
