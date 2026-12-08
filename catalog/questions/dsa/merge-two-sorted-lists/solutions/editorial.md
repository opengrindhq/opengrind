## Collect the values and sort

Walk the first list and write down every value, then walk the second list and do the same. Sort the values, and build a new list from them. The answer is right, but it throws away the fact that both lists are already sorted, and it builds nodes that were not needed. It takes O((m + n) log(m + n)) time and O(m + n) space.

## One pass, re-linking the nodes

Start with a placeholder node in front of the result, and keep a pointer to the last node of the result. Compare the two front nodes. Link the smaller one onto the end of the result, and move forward in the list it came from. Repeat until one list runs out.

The list that is left over is already sorted, and every value in it is at least as large as the last value placed. So it can be linked onto the end of the result in one step.

Take `list1 = 2, 5, 8` and `list2 = 1, 6`:

| Compare | Link onto result |
|---|---|
| 2 vs 1 | 1 (from list2) |
| 2 vs 6 | 2 (from list1) |
| 5 vs 6 | 5 (from list1) |
| 8 vs 6 | 6 (from list2) |
| list2 is empty | 8 (rest of list1) |

The result is 1, 2, 5, 6, 8. Each node is linked once, so the time is O(m + n). The nodes are moved, not copied, so the extra space is O(1).
