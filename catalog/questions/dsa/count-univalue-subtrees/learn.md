## Pattern

Post-order on a tree: settle both children first, and let each hand up one true or false for its parent to use.

## Key insight

If a side's whole subtree holds one value, its top node speaks for all of it. So a node needs two things from each child that exists: its true or false, and its value. No node is read again.

## Questions that lead there

1. Show `question`. Which subtrees here hold a single value? Why does the root's not count?
2. How would you check one subtree on its own? When can the check stop early?
3. Show `each-subtree`, then step through it. How many times is D read, and for which tops?
4. What did B's check find out that A's check also had to work out?
5. What if a node only compares itself with its children? Show `one-level`, then step through it. What did B never hear about?
6. So what should a child tell its parent, in one word?
7. If a child says true, how many of the nodes under it must the parent still compare?
8. Show `hand-up`, then step through it. Predict B, C and A before each step.
9. C has no left child. What should an empty side say, so that it never blocks its parent?
10. Show `false-climbs`. B and C hold the same value. Why is B still false?

## Traps

- **Comparing with the children only.** Ask whether a child can match while something below it differs. Let them run `grandchild-differs`.
- **Skipping a node that has one child.** Ask what an empty side could possibly break. Let them run `lone-child`.
- **Skipping the right side when the left is false.** Ask whether subtrees on the right still need counting. Let them run `ascending-leaves`.

## Prerequisites

- Recursion over a binary tree, with a check for an empty node.
- Using what a recursive call returns.
