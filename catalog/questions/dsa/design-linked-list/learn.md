## Pattern

A linked list built by hand, with a placeholder node in front, a name for the last node and a count.

## Key insight

Every insert or delete changes the link leading into the position, and that link belongs to the node before it. A placeholder in front means there always is a node before. Keeping the last node by name makes adding at the end free of any walk.

## Questions that lead there

1. Show `question`. Say the list after each call. What should the calls to `get` return?
2. Suppose the values sit in an array. Show `shift`, then step through it. Which values move when 3 goes in at the front?
3. Now each value sits in a node with a link to the next. What has to change to put a value between two others?
4. How do you reach position 3 when all you have is the front? Show `walk-end`, then step through it.
5. Which calls in `walk-end` walk over the whole list? What could the object remember to avoid that?
6. To insert at position 1, whose link must change? So where should the walk stop?
7. What is the node before position 0? Show `relink`, and step through the first insert.
8. A new node needs two links. Which one do you make first, and what goes wrong the other way round? Step through the second insert.
9. Step through the delete in `relink`. Which node was last before it, and which is last now?
10. Show `every-call`, then step through it. When does `tail` move, and when does it stay?
11. In `every-call`, go back to the delete. Suppose `tail` had stayed on the removed node. Where would the next `add_at_tail` put its value?
12. Which positions are valid for a read, a delete and an insert? Why is one of them different?

## Traps

- **Leaving tail on a removed node.** Ask: "Which node is last now, and which one does `tail` name?" Let them run `tail-after-delete`, then trace by hand where the 3 is linked.
- **Refusing an insert at the length.** That call adds at the end. Let them run `insert-at-end`.
- **Allowing a delete at the length.** No value sits there. Let them run `delete-at-end`.
- **Forgetting tail when the first value goes in at the front.** That value is also the last one. Let them run `head-then-tail`.
- **Changing the link out of prev first.** Ask: "How do you reach the rest of the list now?" Let them run `middle-insert-delete`.

## Prerequisites

- Singly linked nodes: a value and a link to the next node.
- Walking a list with a loop.
- Writing a class whose calls share state.
