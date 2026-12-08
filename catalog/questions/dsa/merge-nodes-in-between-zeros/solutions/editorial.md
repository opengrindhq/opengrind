## Reuse the zero nodes

Every group of numbers sits between two zeros, and the zero that opens a group is already in the right place for that group's answer node. So walk the list once and keep a pointer to the zero that opens the current group.

Add up values as you pass them. When you reach the next zero, that group is finished. Write the running total into the opening zero, then link it on to this zero, which opens the next group. Restart the total at 0. If this zero is the last node, cut the list here, which drops it.

On the first example, `head = [0, 2, 5, 0, 1, 0, 7, 3, 0]`:

| Node reached | Action | Total | Opener now |
|---|---|---|---|
| 2, 5 | add | 7 | first zero |
| 0 (index 3) | write 7 into the opener, link on | 0 | index 3 |
| 1 | add | 1 | index 3 |
| 0 (index 5) | write 1 into the opener, link on | 0 | index 5 |
| 7, 3 | add | 10 | index 5 |
| 0 (index 8) | write 10, it is last so cut here | 0 | done |

The result is `7, 1, 10`. Each node is visited once, so the time is O(n). The only extra memory is the pointer and the total, so the space is O(1) beyond the list itself.
