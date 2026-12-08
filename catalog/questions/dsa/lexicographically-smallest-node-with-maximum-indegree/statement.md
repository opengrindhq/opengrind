Each edge goes from one node to another. Edge `i` is given as `edges[i] = [from, to]`, a pair of node names. Node names are non-empty strings of lowercase English letters and digits. The same edge may appear more than once, and a node may have an edge to itself.

The indegree of a node is the number of edges that end at it. Among the nodes that appear in the edges, find the ones with the largest indegree. Return the lexicographically smallest of them: the one that comes first when names are compared character by character, with digits before letters, and a shorter name that is a prefix of a longer name comes first.

## Constraints

- `1 <= edges.length <= 10^5`
- Each `edges[i]` has exactly two node names.
- Each node name is between 1 and 10 characters, each a lowercase English letter or a digit.
