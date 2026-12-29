## Pattern

Two pointers that split one linked list into two lists in place, each link going past one node of the other list.

## Key insight

The nodes take turns, so the next node of the same list is always two links away. Link each node past its neighbour and both lists grow with nothing stored. At the end, set the first list's last link to nothing, because it may still lead into the second list.

## Questions that lead there

1. Show `question`. What decides which list a node goes to: its value or its place?
2. How would you do it if you could store every node? Show `rows`, then step through it.
3. After the walk, what must happen to the last node of each row? What do the two rows cost for 5,000 nodes?
4. Show `chains` at its start. From a node in the upper row, how many links away is the next one in that row?
5. Which node must you save before you change the first link, and why?
6. Which link would you write first, and which variable already leads to its new target? Step on through the first blue link.
7. That link used to lead to the second node. Why isn't the second node lost? Step on to the end of the loop.
8. The loop has stopped. Is there a grey arrow left between the rows? Show the last step.
9. When does the loop stop for six nodes? And for five?

## Traps

- **Not ending the first list.** Ask where the last node of the first list points when the loop is over. Let them run `four-nodes`, then show the picture named uncut and step through it.
- **Testing only the even count or only the odd one.** Without the last step, `three-nodes` still passes and `two-equal` fails. Ask what is different.
- **Reading a link of nothing.** With an odd count, the even pointer ends on nothing. Let them run `three-nodes` with a loop that tests only the node after it.
- **Taking a second node that isn't there.** Let them run `example-3` with code that reads the node after the head without checking the head first.

## Prerequisites

- Walking a singly linked list and changing its links.
- Knowing that a node can be reached only through a link or a variable that points at it.
