## Copy the values, then rebuild

Walk the list once and copy each value into an array. Reverse every full block of `k` values in the array. Then build a new list from the array, one node per value.

This is correct and easy to get right. It takes O(n) time and O(n) extra space for the array and the new nodes. The follow-up asks for constant extra space, so the next approach works on the nodes themselves.

## Reverse each full block in place

Put a placeholder node in front of the head so every block looks the same. Keep a pointer to the node just before the current block. From there, walk `k` nodes ahead. If the walk runs off the end, the block is short, so stop and leave the rest alone.

If the block is full, relink its nodes so they run backwards. The block's old first node becomes its last node, and it should point to the node after the block. Then point the node before the block at the block's new first node, and move the pointer to the old first node.

Take the list `10, 20, 30, 40, 50, 60, 70` with `k = 4`. The first block `10, 20, 30, 40` is full, so it becomes `40, 30, 20, 10`, and the node before it, the placeholder, points at `40`. The next walk from `10` finds only three nodes, `50, 60, 70`, so the walk stops and that tail stays as it is.

Each node is relinked at most once, and the walk moves forward through the list. That makes it O(n) time and O(1) extra space.
