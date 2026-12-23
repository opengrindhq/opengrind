## Pattern

Remember the values you have visited in a hash set, and ask it for the partner each new node needs.

## Key insight

Once you pick a node, its partner's value is fixed: the target minus the node's value. Any pair has a node that is visited second, and by then the first is in the set. So one question to the set settles a node against every node before it.

## Questions that lead there

1. Show `question`. Pick any node. What value would its partner have to hold?
2. This is a search tree. How would you look for that value from the root?
3. Show `search-again`, then step through it. Which nodes do the searches compare, again and again?
4. How many comparisons could that take on 10,000 nodes in one long chain?
5. By the time you reach a node, you have visited others. What could you keep from them, so you don't search again?
6. Show `ask-the-set`, then step through it. 10 asks for 12 and doesn't find it. Is that pair lost?
7. Does the order of the walk change the answer?
8. How do you know no pair was missed when the walk ends? Show `every-pair-settled`, then step through it.
9. In that picture 10 needs its own value. Why doesn't it find itself?
10. What does the set cost, and what did it save?

## Traps

- **Pairing a node with itself.** Ask: "Is there a second node with this value?" Let them run `single-node-double`.
- **Looking only at a node's children.** Ask: "Where in the tree can the partner be?" Let them run `grandchild-pair`.
- **Forgetting negative values.** Ask: "Can the partner be larger than the target?" Let them run `negative-pair`.

## Prerequisites

- Binary search trees: smaller values on a node's left, larger ones on its right.
- Visiting every node of a tree, with calls or with a list of nodes still to visit.
- Hash sets: adding a value and asking whether a value is there.
