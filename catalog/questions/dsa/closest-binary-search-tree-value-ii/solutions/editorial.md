## Sorted values, then the best window of k neighbours

Walk the tree in order: left subtree, node, right subtree. In a binary search tree this gives the values from smallest to largest. An explicit stack does the walk, so a long chain of nodes cannot overflow the call stack.

With the values sorted, the k nearest values to the target are always k neighbours in a row. Call a run of k values a window. Each window starts at some position `lo`, and the best window is the one whose distances are smallest.

To find it, compare two windows that differ by one step. Window `lo` covers positions `lo` to `lo + k - 1`. Window `lo + 1` drops `lo` and adds `lo + k`. Look at the outer values: the first value of window `lo`, and the value just after it. If the first value is farther from the target than the value just after the window, the window can move right. Otherwise the best window starts at `lo` or further left. This is a binary search over `lo`.

On the first example, `root = [5, 2, 8, 1, 3, 6, 9]`, the sorted values are 1, 2, 3, 5, 6, 8, 9. With target 4 and k 2, the search settles on the window 3, 5, because 3 and 5 are each 1 away.

Time is O(n) for the walk and O(log n) for the search. Space is O(n) for the sorted values.
