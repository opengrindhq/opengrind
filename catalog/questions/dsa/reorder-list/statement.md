You get the head of a singly linked list of values. Rearrange its nodes so they read: the first node, then the last, then the second, then the second-last, and so on, alternating from the two ends until every node is placed.

<figure data-figure="question"></figure>

Change only the links between nodes. Each node keeps its own value, and values may repeat. The list is changed in place, so nothing needs to be returned. The first node stays first, and the result is read by walking from `head`. Try to use constant extra space.

## Constraints

- The list has between 1 and 5 * 10^4 nodes.
- `1 <= Node.val <= 1000`
