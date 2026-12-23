## Pattern

Two pointers that split one list into two chains in place, then join them with one link.

## Key insight

Odd and even positions take turns, so the next node of the same group is always two links away. Link each node past its neighbour and two chains grow, with nothing stored. One join at the end puts the even chain after the odd one.

## Questions that lead there

1. Show `question`. What decides whether a node is blue or orange: its value or its position?
2. You know the new order. How would you reach each of its nodes with no cleverness at all? Show `rewalk`, then step through it.
3. What do the grey nodes cost for a list of 10,000 nodes?
4. What could you store so that no walk is repeated? Show `pick`, then step through it. What does that cost?
5. Show `chains` at its start. From an odd node, how many links away is the next odd node?
6. So which link would you write first, and what value do you already have for it? Step once past the start.
7. The link into the first even node has just been overwritten. Who still knows where that node is? Step on to the end of the loop.
8. Now you have two chains. Which one link finishes the list, and what did you have to save for it? Show the last step.
9. When does the loop stop for six nodes? And for five?

## Traps

- **Dropping the even chain.** Ask which nodes can be reached from head after the loop. Let them run `trap-join`, then show the picture dropped and step through it.
- **Grouping by value.** Ask whether a node's value decides its place in the answer. Let them run `trap-value-parity`.
- **Reading a link of nothing.** With an odd count, the even pointer ends on nothing. Let them run `three-nodes` with a loop that tests only the node after it.
- **Leaving an old link on the last node of the array version.** Let them run `three-nodes`. Ask what 6 still points at.

## Prerequisites

- Walking and relinking a singly linked list.
- Knowing that a node can be reached only through a link or a variable that points at it.
