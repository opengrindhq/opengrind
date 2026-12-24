You are given `head`, the first node of a singly linked list, and an integer `k`. Split the list into `k` parts.

- Each part is a run of neighbouring nodes, and the parts keep the order of the list.
- The sizes of any two parts differ by at most one.
- A part is never shorter than a part that comes after it.

The picture below shows the first example, with `k = 2`.

<figure data-figure="question"></figure>

Return a list of the `k` parts in order, each given by its first node. A part with no nodes is an empty list. This happens when `k` is larger than the number of nodes.

## Constraints

- The number of nodes is in the range [0, 1000].
- Each node holds an integer from 0 to 1000.
- 1 <= k <= 50
