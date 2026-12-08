## Pattern

Pieces that fit into each other, one piece per value, followed by a single check of the joined result.

## Key insight

Each value can appear only once in a valid tree, so each piece hangs at one fixed place. Once the pieces are joined, the only question is whether the whole is a valid search tree. An in-order walk answers it: the values must rise strictly, and every piece must be reached.

## Questions that lead there

1. How many trees hang from another, and which one is left over?
2. What goes wrong if one value sits in two leaves?
3. What goes wrong if two trees hang under each other?
4. After joining, which values does a node need to be compared with?
5. Why does an in-order walk check all the ancestors at once?

## Traps

- **Checking only the parent.** Ask what a value deep in a left subtree must be smaller than. Let them run `ancestor-violation`.
- **Taking the first tree as the root.** Ask which tree nothing hangs from. Let them run `tree-order-trap`.
- **Two leaves with the same value.** Ask how many times a root value can be used. Let them run `leaf-value-twice`.
- **A loop beside a separate tree.** Ask whether reaching every node is enough to check, and whether one unhung tree is enough. Let them run `detached-loop`.
- **Two trees that hang under each other.** Ask whether any tree is left without a parent. Let them run `pointing-pair`.

## Prerequisites

- Binary search tree rules, and in-order traversal.
- Dictionaries that map a value to its position.
