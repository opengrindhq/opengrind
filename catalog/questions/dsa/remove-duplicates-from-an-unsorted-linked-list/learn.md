## Pattern

One walk over a linked list, with a hash set of the values kept so far to decide which nodes go.

## Key insight

A node is a repeat exactly when its value is in some earlier node. The list is not sorted, so that node can be anywhere behind. Remember every kept value, and one lookup settles each node. To remove a repeat, link the last kept node past it.

## Questions that lead there

1. Show `question`. What makes a node one that has to go?
2. Step through `compare-all`. Which nodes are read more than once, and how much work is that on a long list?
3. If the list were sorted, where would the repeats sit? Is that true here? Show `neighbours`, then step through it.
4. Take a node in the middle. What must you know about the nodes before it to decide whether it stays?
5. What could hold all those values, and answer "is it there?" quickly?
6. When a node has to go, whose link changes? Step through `walk`. When does prev move, and when does it stay?
7. Can the first node ever be removed? What does that mean for what you return?

## Traps

- **Checking only the next node.** Ask what happens when the repeat is two nodes away. Let them run `spaced-repeat`.
- **Removing the first node too.** Ask which node with a repeated value should stay. Let them run `pair-same`.
- **Moving prev after a removal.** Ask which node is the last one kept when several repeats sit in a row. Let them run `all-same`.

## Prerequisites

- Linked lists: a node holds a value and a link to the next node.
- Removing a node by linking the one before it to the one after it.
- Hash sets: checking whether a value is there in constant time on average.
