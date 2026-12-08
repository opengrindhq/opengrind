## Pattern

A walk from the root down a tree, where each node's value depends on who reaches it first.

## Key insight

Alice's share at a gate depends only on how far the gate is from the root, and on whether Bob gets there sooner. Bob's walk is one path, so his times are known in advance. A running total passed from parent to child then gives every leaf's answer in one pass.

## Questions that lead there

1. How many seconds does Alice need to reach a node? How many does Bob?
2. Which gates does Bob ever reach? Could the answer depend on gates he never passes?
3. For a gate both reach, what decides whether Alice gets all of it, half, or nothing?
4. If you know Alice's total at a node's parent, what is her total at the node?
5. A path to a leaf shares its top part with other leaves. Do you need to add that part again for each one?
6. In what order must you visit the nodes so that a parent is always done before its children?

## Traps

- **Ignoring Bob.** Ask: "Has Bob already opened any of the gates on Alice's path?" Let them run `bob-behind`.
- **Giving the tie to Alice.** Ask: "What happens to a gate that both of them reach in the same second?" Let them run `tie-half`.

## Prerequisites

- Trees as adjacency lists, and rooting a tree at a chosen node.
- Breadth-first or depth-first traversal from the root.
