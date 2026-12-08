## Count the listed nodes from the bottom up

Every node has a count: how many listed nodes sit at that node or below it. A node is a common ancestor of all the listed nodes exactly when its count equals the number of listed nodes. Those nodes form a chain from the root down to the answer, so the answer is the deepest one.

To get every count in one pass, list the nodes breadth first, so each node comes before its children. Then walk the list backwards. Each node's count is 1 if it is listed, plus its children's counts, which are already known. The first node met with a full count is the deepest one, so return it.

On the first example, `root = [8, 4, 13, 2, 6, 11, 17]` and `nodes = [2, 6]`, the breadth-first list is 8, 4, 13, 2, 6, 11, 17. Walking backwards:

| Node | Listed? | Count | Full (2)? |
|---|---|---|---|
| 17 | no | 0 | no |
| 11 | no | 0 | no |
| 6 | yes | 1 | no |
| 2 | yes | 1 | no |
| 13 | no | 0 | no |
| 4 | no | 1 + 1 = 2 | yes, answer 4 |

Each node is visited once, so the time is O(n). The counts and the list take O(n) space.
