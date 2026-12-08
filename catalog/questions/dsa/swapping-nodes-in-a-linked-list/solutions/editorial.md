## Copy the values into a list and swap there

Walk the list once and store each value in an array. The node k from the start is at index k - 1, and the node k from the end is at index n - k. Swap those two array entries, then write the array back into the nodes in order. That is O(n) time and O(n) extra space. It works, but it keeps a copy of every value.

## Two cursors k apart

Move one cursor k - 1 steps from the head. It now sits on the k-th node from the start. Start a second cursor at the head and move both together until the first one reaches the last node. The first cursor has moved n - k steps, so the second cursor has moved n - k steps too, and it sits on the node at index n - k. That is the k-th node from the end. Swap the two values.

On the first example, [8, 4, 2, 9, 1] with k = 2 (n = 5): the first cursor starts at index 1 (value 4). The second cursor starts at index 0 and moves three steps while the first moves three steps, ending at index 3 (value 9). Swapping gives 8, 9, 2, 4, 1.

Each cursor walks the list once, so the time is O(n), and the extra space is two pointers, O(1). Swapping values rather than relinking nodes keeps the rest of the list as it is.
