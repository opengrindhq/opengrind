## Search the list for each neighbour

Keep one list of the vertices reached so far, starting with 0, and read it in order. For each neighbour, check whether it is already in that list by searching the whole list. If not, append it.

This is correct and needs no separate seen marks, but every check scans the list. With 100,000 vertices, a star from vertex 0 makes almost 100,000 checks against a list that grows to the same size, so the total work is `O(n * m)` in the worst case. That is too slow for the largest tests.

## The output list doubles as the line

The order in which vertices join the line is the order they are visited. So keep one list of vertices in that order, starting with 0, and read it with an index. Each neighbour not yet seen is marked and appended to the end. When the index reaches the end of the list, the walk is done, and the list is the answer.

Walk through `[[2, 1], [3], [3], []]`. The list starts as `[0]`. Reading 0 appends 2 and then 1, giving `[0, 2, 1]`. Reading 2 appends 3, giving `[0, 2, 1, 3]`. Reading 1 finds 3 already seen. Reading 3 finds nothing new. The answer is `[0, 2, 1, 3]`.

Each vertex is appended once and each entry of a list is looked at once, so this takes `O(n + m)` time and `O(n)` space.
