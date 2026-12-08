Take a linked list whose nodes hold integers, plus an integer `k` that is at least 1. Walk from the front in consecutive chunks of `k` nodes. The first chunk is flipped, the next chunk is left untouched, the one after that is flipped, and so on until no nodes remain. A flipped chunk that is the final one and holds fewer than `k` nodes is still flipped. A chunk that is left untouched is never altered, even when it is short. When `k` is larger than the node count, the first chunk is the entire list. Give back the front node of the rearranged list. Values are not changed, only their sequence.

## Constraints

- `1 <= n <= 5 * 10^4`, where `n` is the number of nodes
- `-10^9 <= value <= 10^9` for each node
- `1 <= k <= 5 * 10^4`
