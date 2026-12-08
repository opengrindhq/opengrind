You are handed a chain of nodes, where each node holds a value and points to the following node, plus a number `k`. Start from the tail and count backwards: the tail is 1 step back, the node before it is 2 steps back, and so on. Take the node that is `k` steps back, detach it, and make it the new first node. The remaining nodes keep their relative order. Return the head of the rearranged chain.

A valid `k` is always supplied.

## Constraints

- `1 <= n <= 200000`, where `n` is the number of nodes
- `1 <= k <= n`
- `-10^9 <= value <= 10^9`
