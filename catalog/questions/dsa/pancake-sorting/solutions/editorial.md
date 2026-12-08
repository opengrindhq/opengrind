## Search every arrangement

Treat each arrangement of the plates as a node, and each flip as an edge to the arrangement it makes. A breadth-first search from the starting arrangement reaches the sorted one using the fewest flips, and the flips can be read back along the path. The search has to remember every arrangement it has seen. There are n! arrangements, so the time is O(n! * n^2), since each arrangement tries up to n flips that each copy n plates, and the space is O(n! * n). This works for a handful of plates, and it is a useful check for small inputs, but it cannot handle 100 plates.

## Place the largest plate with at most two flips

Work from the largest value down. Once the largest unplaced value is in its slot at the bottom of the unsorted part, forget it. A flip of length k only reverses the top k plates, so the placed plates below are never touched again.

To place a value at position `size - 1`, first find it. If it is not on top, flip the top `i + 1` plates to bring it up. Then flip the top `size` plates, which drops it into its slot. That is at most two flips per value, so the answer is at most `2n` flips, well inside the limit of `10n`. Each flip reverses up to n plates, so the time is O(n^2), with O(n) space for a working copy.

Walkthrough on `arr = [4, 1, 3, 2]`. The value 4 is at index 0, which is already on top, so flip 4 plates: the stack becomes `[2, 3, 1, 4]`. Next, the value 3 is at index 1, not in slot 3. Flip the top 2 plates to bring it up: `[3, 2, 1, 4]`. Flip the top 3 plates to drop it into its slot: `[1, 2, 3, 4]`. The answer is `[4, 2, 3]`.
