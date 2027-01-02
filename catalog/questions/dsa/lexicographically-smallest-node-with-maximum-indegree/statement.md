You are given a list of directed edges between named nodes. Edge `i` is `edges[i] = [from, to]`: it starts at the node `from` and ends at the node `to`.

The **indegree** of a node is the number of edges that end at it. The same edge may appear more than once, and each copy counts. An edge may start and end at the same node, and it counts too.

Return the name of the node with the largest indegree. If several nodes tie, return the lexicographically smallest name. Names are compared character by character, and digits come before letters. If one name is the beginning of another, the shorter name comes first.

The picture below shows the fourth example, where three nodes tie.

<figure data-figure="question"></figure>

## Constraints

- `1 <= edges.length <= 10^5`
- Each `edges[i]` holds exactly two node names.
- Each name has 1 to 10 characters, all lowercase English letters or digits.
