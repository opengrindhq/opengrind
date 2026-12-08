## Walk the lists with a depth

Each integer's weight is the number of lists around it. Walk the outer list at depth 1. For each integer, add its value times the current depth. For each nested list, walk its contents with the depth one higher. The depth is passed down as an argument, so when the walk leaves a list, the depth goes back to what it was for the list's siblings.

Each item is visited once, so the time is O(total items). The stack is as deep as the nesting, so the extra space is O(max depth).

Walk through the second example, `[1, [[2]], 3]`:

| Item | Depth | Contribution | Running total |
|---|---|---|---|
| 1 | 1 | 1 x 1 = 1 | 1 |
| `[[2]]` is a list, walk it at depth 2 | | | |
| `[2]` is a list, walk it at depth 3 | | | |
| 2 | 3 | 2 x 3 = 6 | 7 |
| 3 | 1 | 3 x 1 = 3 | 10 |

The answer is 10. The 3 comes back to depth 1 because the walk of the nested lists has returned, so it is weighted once.

A common slip is to use a single depth counter that is never reduced when a list ends. The walk above avoids that by giving each call its own depth.
