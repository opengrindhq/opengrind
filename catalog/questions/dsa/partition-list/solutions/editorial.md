## Two chains in one pass

Walk the list once and split it into two new chains. A node whose value is below `x` joins the small chain. Every other node joins the large chain. Each chain grows at its tail, so the nodes keep the order they had in the original list.

When the walk ends, the small chain's tail links to the large chain's head. The large chain's tail must also be set to end the list. That second step matters: the last node of the large chain may still point at a node that was moved into the small chain.

Take `head = [3, 1, 2]` and `x = 2`:

| Node value | Group | Small chain | Large chain |
|---|---|---|---|
| 3 | large (3 is at or above 2) | | 3 |
| 1 | small (1 is below 2) | 1 | 3 |
| 2 | large (2 is at or above 2) | 1 | 3, 2 |

Link the small tail (1) to the large head (3), end the large chain after 2, and the result is `[1, 3, 2]`.

Each node is visited once and each link is set once, so the time is O(n). The method uses only a few pointers, so the extra space is O(1).
