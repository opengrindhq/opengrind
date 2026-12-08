Given the head of a singly linked list of integers and an array `blocks` of sizes, rearrange the list one slice at a time.

Cut the list into slices from its front. The first slice takes `blocks[0]` nodes, the next slice takes `blocks[1]` nodes directly after it, and so on. Flip each slice so its nodes come out in the opposite order, while the slices keep their positions.

When a size is larger than the number of unused nodes, flip those leftover nodes as one last slice and disregard every later size. If the sizes run out before the nodes do, the remaining nodes stay as they are. Only the links change; each node keeps its own value.

Return the new head.

## Constraints

- `1 <= length of head <= 10^5`
- `1 <= blocks.length <= 10^5`
- `1 <= blocks[i] <= 10^5`
- `-10^9 <= node value <= 10^9`
