## Pattern

Post-order on a tree: decide the children first, and let each one report just enough for its parent to decide without looking further down.

## Key insight

A node only has to beat the largest value on its left and stay below the smallest value on its right. If each search tree reports its size, its smallest value and its largest value, two reports settle the parent.

## Questions that lead there

1. Show `question`. Which subtrees here are search trees, and which is the largest?
2. How would you check one subtree on its own? What do its values do when you read them in order?
3. Show `each-subtree`, then step through it. How many times is node 7 read, and why?
4. What does node 5's walk find out that node 10's walk also had to work out?
5. Suppose a child reports only "I passed" and its size. Show `children-only`, then step through it. Which value was never compared with the root?
6. A side can hold thousands of values. Which single value on the left could break the rule first? Which one on the right?
7. So what should each subtree report? Show `reports`, then step through it up to node 5.
8. Predict node 15 and node 10 before each step. Why does node 10 fail without comparing a value?
9. Show `deep-value`. What does node 5 report this time, and what does the root do with it?
10. What should an empty side report so that it never blocks its parent?

## Traps

- **Comparing with the children only.** Ask whether a value two levels down on the left can be larger than the node. Let them run `local-trap`.
- **Letting equal values pass.** Ask whether a value equal to the node may sit on either side. Let them run `equal-values`.
- **Returning only the root's result.** The root can fail while a subtree below it is the answer. Let them run `example-1`.

## Prerequisites

- Binary trees, and visiting children before their parent.
- Search trees, and reading one in order.
