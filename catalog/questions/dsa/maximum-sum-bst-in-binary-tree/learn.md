## Pattern

Post-order on a tree: decide the children first, and let each one report just enough for its parent to decide without looking further down.

## Key insight

A node only has to beat the largest value on its left and stay below the smallest value on its right. If each search tree reports its sum, its smallest value and its largest value, two reports settle the parent.

## Questions that lead there

1. Show `question`. Which subtrees here are search trees, and what does each add up to?
2. How would you check one subtree on its own? What happens if you do that for every node of a long chain?
3. What does node 9's check find out that node 4's check also has to work out?
4. Suppose a child reports only "I passed" and its sum. Show `children-only`, then step through it up to node 4. Which value was never compared with node 4?
5. A side can hold thousands of values. Which single value on the left would break the rule first? Which one on the right?
6. So what should each subtree report? Show `reports`, then step through it up to node -3.
7. Node -3 is a search tree of two nodes. Why does the best sum not go up?
8. Predict nodes 9, 4 and 1 before each step. Why does node 1 fail without comparing a value?
9. What should an empty side report so that it never blocks its parent?
10. What is the answer when every value is negative, and where should the best start?

## Traps

- **Comparing with the children only.** Ask whether a value two levels down can be on the wrong side of the node. Let them run `grandchild-violation-trap`.
- **Starting the best at the first sum, or at minus infinity.** Ask what the empty tree adds up to. Let them run `all-negative-trap`.
- **Returning only the root's result.** The root can fail while a subtree below it is the answer. Let them run `example-2`.
- **Taking the largest search tree.** Ask whether adding a node can lower the sum. Let them look at node -3 in `example-4`.

## Prerequisites

- Binary trees, and visiting children before their parent.
- What makes a tree a binary search tree.
