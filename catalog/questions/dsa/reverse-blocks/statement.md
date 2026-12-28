You are given the `head` of a singly linked list of integers and an array `blocks` of block sizes. Reverse the list one block at a time, and return the new head.

Cut the list into blocks from the front. The first block is the first `blocks[0]` nodes, the second is the next `blocks[1]` nodes, and so on. Reverse the order of the nodes inside each block. The blocks themselves stay in the same order.

The sizes and the list may not end together:

- If a size is larger than the number of nodes left, reverse the nodes that are left as one last block. Later sizes are not used.
- If the sizes run out first, the nodes that are left stay as they are.

Change only the links between nodes, not the values in them. Values may repeat.

<figure data-figure="question"></figure>

## Constraints

- `1 <= length of head <= 10^5`
- `1 <= blocks.length <= 10^5`
- `1 <= blocks[i] <= 10^5`
- `-10^9 <= node value <= 10^9`
