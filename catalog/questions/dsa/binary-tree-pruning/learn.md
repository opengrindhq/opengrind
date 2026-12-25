## Pattern

A post-order walk that rewrites a tree: both children are settled before their parent, and each call returns the parent's new child.

## Key insight

Once a node's children are settled, a child that is still there has a 1 in its subtree, and a child that is gone has none. So the node stays exactly when its value is 1 or a child is still there.

## Questions that lead there

1. Show `question`. The root holds 0. Does it go or stay, and how do you know?
2. For any one node, how could you find out whether a 1 lies in its subtree?
3. Do that at every node. Show `search-each`, then step through it. Which nodes are looked at twice?
4. What does the root's search learn about the left side that the next search has to find out again?
5. Suppose both children are already settled. What does a child that is still there tell you? And one that is gone?
6. So what is the whole check at a node? Show `settle`, then step through it.
7. What should a call return for a node that stays, and for one that goes? What does the parent do with it?
8. What if you only removed the 0 leaves the tree starts with? Show `first-leaves`, and ask what is left behind.
9. What does the caller get back when the root itself goes?

## Traps

- **Removing only the first leaves.** Ask what the 0 above a removed leaf looks like now. Let them run `zero-chain-trap`.
- **Dropping every 0.** Ask whether a 0 can sit above a 1. Let them run `zero-root-with-one-below`.
- **Deciding before the children are settled.** A child that is there now may be gone later. Let them run `two-zero-branches`.
- **Not storing what comes back.** The parent still holds the removed child. Let them run `leaves-to-drop`.
- **Returning the root whatever happens.** The root may have to go too. Let them run `zero-pair`.

## Prerequisites

- Recursion over a binary tree, using what each call returns.
- What a subtree and a leaf are.
