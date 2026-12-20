## Pattern

Hand each node the range its ancestors leave it, or visit the nodes left side, then node, then right side, and check that the values strictly increase.

## Key insight

A node must be on the correct side of every ancestor, not only its parent. Each turn on the path down adds one limit, so a node needs just two numbers: the value it must stay above and the value it must stay below. The same fact means a valid tree's in-order walk meets its values in increasing order, so each value only has to beat the one before it.

## Questions that lead there

1. Show `question`. Which values must sit in the root's right side, and are they all larger than the root?
2. What is the simplest check you can think of for one node? Show `parent-only`, then step through it.
3. Every check passed. Why is the tree still not valid? Which pair of nodes did no step compare?
4. What is the honest check, straight from the rule, and how much work is it on a long chain?
5. A node hangs under the right of 7 and the left of 9. Which values must it stay above and below?
6. What does a left child take from its parent, and what does a right child take? Show `ranges`, then step through it.
7. Why are a lower and an upper limit enough, however deep the node is?
8. If you visit the left side, then the node, then the right side, in what order do a valid tree's values come out?
9. So what is the only comparison each value needs? Show `in-order`, then step through it.
10. What should the previous value start at, so that it never clashes with a real value?

## Traps

- **Checking only against the parent.** Ask which nodes a value deep down must be compared with. Let them run `grandparent-trap`, then `deep-left-value`.
- **Allowing equal values.** Ask what the statement says about a value equal to an ancestor. Let them run `equal-child`.
- **A starting value that is also a legal value.** Ask what happens if the tree holds the smallest 32-bit integer. Let them run `extreme-values-valid`.
- **Recursion on a deep tree.** Ask how deep the call stack gets on a chain of 10,000 nodes. Let them run `chain-valid`.

## Prerequisites

- Binary trees: children, leaves, and walking down from the root.
- A stack, used to come back to nodes later in place of recursion.
