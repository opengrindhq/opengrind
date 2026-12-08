## Remove each repeat when you meet it

Walk the list from the head. Each node either holds a value you have already kept earlier in the list, or it holds a new value. A new value is kept and remembered. A repeat is unlinked, so the node before it points past it. Kept nodes stay in their original order, and the first copy of every value is the one that survives.

Keeping the kept values in a hash set makes each check a single lookup. The list is walked once, so this takes O(n) time and O(n) space, where n is the number of nodes.

## Compare every later node

Take each node in turn and unlink every later node with the same value. This is simple and correct, but for 10,000 nodes it can mean about 50 million comparisons: O(n^2) time and O(1) space.

## Walkthrough

On the first example, the list is 7, 1, 7, 5, 1, 9, 5.

| Node | Seen before? | Action | List so far |
|---|---|---|---|
| 7 | no | keep | 7 |
| 1 | no | keep | 7, 1 |
| 7 | yes | unlink | 7, 1 |
| 5 | no | keep | 7, 1, 5 |
| 1 | yes | unlink | 7, 1, 5 |
| 9 | no | keep | 7, 1, 5, 9 |
| 5 | yes | unlink | 7, 1, 5, 9 |

The result is 7, 1, 5, 9. The previous-node pointer always sits on the last kept node, which is why each unlink joins the list correctly.
