## Pattern

Breadth-first search on a tree, one level at a time, with a small check on each node.

## Key insight

A node needs only two facts to be checked: its level's number, and the value just before it on the same level. The number decides odd or even, and which way the values go. When a new level starts, the last value is forgotten.

## Questions that lead there

1. Show `question`. What does the level's number decide?
2. In that tree, 5 and 9 are neighbours on their level. Do they have the same parent?
3. If you hold one level's nodes from left to right, how do you get the next level in order?
4. You are checking 9 on level 2. Must you compare it with both 3 and 5? Why is one enough?
5. What is the first node of a level compared with?
6. Show `level-check`, then step through it. Before each step, ask which rule applies and what the node is compared with.
7. Do any of the arrows go from one level to another? Why not?
8. Show `equal-values`, then step through it. Which check fails, and on which node?
9. Show `carried`, then step through it. This tree is fine. Why does this version say false?
10. How many nodes are held at once, in the worst case?

## Traps

- **Counting the root as level 1.** Every rule is then swapped. Ask: "Must the root be odd or even?" Let them run `one-node-even`.
- **Letting equal values pass.** Ask: "Does a level with 5 and then 5 rise?" Let them run `equal-neighbours`.
- **Keeping the last value when a new level starts.** Ask: "What comes before the first node of a level?" Let them run `carried-over`.

## Prerequisites

- Binary trees: the root, left and right children, and levels.
- A queue, where the first item added is the first one taken.
- Telling odd from even with the remainder after dividing by 2.
