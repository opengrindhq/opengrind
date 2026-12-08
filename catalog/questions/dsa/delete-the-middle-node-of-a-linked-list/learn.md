## Pattern

Two walkers move through the same list at different speeds. When the faster one stops, the slower one has reached a place you can use.

## Key insight

If one walker moves twice as fast, then when it reaches the end the other is at the middle. You only need to keep one node behind the middle so you can unlink it.

## Questions that lead there

1. How many passes does a counting solution make? Could you find the middle without knowing the count?
2. If one walker covers two nodes while another covers one, where is the slow one when the fast one runs out?
3. Why does the fast walker stop at the last node, and what does that say about the slow one?
4. To remove a node from a singly linked list, which node do you need to change?
5. What happens when the middle is the first node?

## Traps

- **Upper middle.** Ask where the middle of five nodes sits when counting from zero. Let them run `odd-five-trap`.
- **Lower middle.** Ask what the middle of four nodes is. Let them run `even-four-trap`.
- **Single node.** When the list has one node, nothing sits before the middle. Let them run `single-node`.
- **Equal values.** Equal values are not a clue. The position decides which node goes. Let them run `all-ones`.

## Prerequisites

- Singly linked lists: nodes that point to the next one.
- Changing a link to skip a node.
- Dividing by two and rounding down.
