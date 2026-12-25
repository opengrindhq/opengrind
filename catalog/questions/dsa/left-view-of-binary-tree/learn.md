## Pattern

Visit every node of a tree once and keep one answer for each level. Either read whole levels and take the first node, or walk in an order that meets the wanted node first.

## Key insight

If a walk finishes the whole left side of every node before its right side, it meets each level's nodes from left to right. So the first node met at each depth is the one seen from the left.

## Questions that lead there

1. Show `question`, the tree first. Which node do you see on each level? Then add the list. Which of those nodes are on the right side of the root?
2. What if you only followed left children from the root? Show `left-edge`, then step through it. Which levels does it miss, and why?
3. Suppose you hold every node of one level, left to right. Which one do you see? Where are the nodes of the next level?
4. Show `levels`, then step through it. Node 35 is hidden. Why must its children still be gathered?
5. That plan holds a whole level to use one node of it. In what order would a walk have to go to meet the seen node first?
6. When you arrive at a node, how can you tell whether its depth already has an answer?
7. Show `left-first`, then step through it. Why is 35 crossed out? Why is 17 kept, although it is under 35?
8. How many calls are open at once, and which shape of tree makes that largest?

## Traps

- **Going right first.** Ask: "Which node of each level does your walk meet first?" Let them run `shallow-left-leaf`, where it reports 3 on the second level instead of 2.
- **Following only left children.** Ask: "What do you see on the second level when the root has no left child?" Let them run `right-only-pair`.
- **One path down, left child if there is one, otherwise right.** Ask: "What if the left child has no children but its sibling does?" Let them run `example-4`.
- **Adding missing children to the next level.** Ask: "If a missing child takes up a place, what is the first entry of that level?" Let them run `left-missing-then-split`.
- **Empty trees.** Ask what the answer is with no nodes. Let them run `empty-tree`.

## Prerequisites

- Binary trees: a node, its left and right children, and its depth below the root.
- A function that calls itself on each child, passing the depth down.
- Reading a tree written as a list one level at a time, with `null` for a missing child.
