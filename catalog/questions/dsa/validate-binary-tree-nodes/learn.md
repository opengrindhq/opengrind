## Pattern

Check the shape of a structure before trusting it: count the links that point at each node, then walk from the one node nothing points at.

## Key insight

A tree needs exactly one node with no parent, and every other node has exactly one parent. Once that holds, a walk from the root can't come back to a node it has already seen. So if the walk reaches every node, the whole thing is one tree.

## Questions that lead there

1. Which node is allowed to have no parent? How many such nodes can there be?
2. How do you find how many parents each node has, from the two child lists?
3. What goes wrong if a node has two parents? Can you spot that without walking?
4. Once the parent counts look right, where do you start the walk?
5. How do you know the walk has reached everything?

## Traps

- **Assuming node 0 is the root.** Ask: "Could the root be any node?" Let them run `root-not-zero`.
- **Ignoring cycles.** Ask: "Can a group of nodes point only at each other?" Let them run `cycle-with-extra-root` and `self-loop`.
- **Missing a node with two parents.** Ask what the walk sees when it reaches the same node twice. Let them run `double-claimed-child`.

## Prerequisites

- Walking a graph with a stack or a queue.
- Counting with an array indexed by node number.
