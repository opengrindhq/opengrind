Here is a rooted tree with n nodes, given as a flat list called `encoded`, in no particular order. Each node has a distinct value and some children, which are other nodes in the tree. Find the value of the node that nobody lists as a child, and return it.

The flat list is built like this. Walk the nodes in the order they are given. For each one, write its value, then how many children it has, then the values of those children in order. Concatenate everything into one list.

## Constraints

- `1 <= n <= 10^4`, where `n` is the number of nodes
- Each node value is unique, with `1 <= value <= 10^4`
- Each node has at most 10 children
- The input always describes one valid tree with exactly one root
