## Pattern

Visit every node of a tree once and keep one answer for each level. Either read whole levels and take the last node, or walk in an order that meets the wanted node first.

## Key insight

If a walk finishes the whole right side of every node before its left side, it meets each level's nodes from right to left. So the first node met at each depth is the one seen from the right.

## Questions that lead there

1. Show `question`, the tree first. Which node do you see on each level? Then add the list. Which of those nodes are on the left side of the root?
2. What if you only followed right children from the root? Show `right-edge`, then step through it. Which levels does it miss, and why?
3. Suppose you hold every node of one level, left to right. Which one do you see? Where are the nodes of the next level?
4. Show `levels`, then step through it. Node 40 is hidden. Why must its children still be gathered?
5. That plan holds a whole level to use one node of it. In what order would a walk have to go to meet the seen node first?
6. When you arrive at a node, how can you tell whether its depth already has an answer?
7. Show `right-first`, then step through it. Why is 40 crossed out? Why is 17 kept, although it is under 40?
8. How many calls are open at once, and which shape of tree makes that largest?

## Traps

- **Going left first.** Ask: "Which node of each level does your walk meet first?" Let them run `left-view`, where it gives `[1, 2]`.
- **Following only right children.** Ask: "What do you see on a level the right edge never reaches?" Let them run `left-leaning`.
- **One path down, right child if there is one, otherwise left.** Ask: "What if the right child has no children but its sibling does?" Let them run `short-right-branch`.
- **Empty trees.** Ask what the answer is with no nodes. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- A function that calls itself on each child, passing the depth down.
- Reading a tree written as a list one level at a time, with `null` for a missing child.
