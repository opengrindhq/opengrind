## Insert each node into a sorted list

Take the nodes one at a time and build a sorted list from them. For each node, walk the sorted list from a dummy head until you find where it belongs, then link it in. The rest of the list is saved first, so the walk does not lose it.

This is simple and correct. But each new node may walk past every node already sorted. With 50,000 nodes that is over a billion steps in the worst case. It is O(n²) time and O(1) space.

## Split in the middle and merge

Split the list in half. A slow pointer moves one step at a time and a fast pointer moves two, so when the fast one reaches the end, the slow one is at the middle. Cut the list there. Sort each half the same way. Then merge the two sorted halves.

Merging takes one pass. Keep a dummy head, and at each step link whichever front node is smaller. When one half runs out, attach the rest of the other. Nodes are relinked, never copied.

Each level of splitting costs one pass over the nodes, and there are about log n levels. So the time is O(n log n). The recursion goes about log n deep, which is the only extra space used.

On the example `[6, 1, 5]`: the slow pointer stops on the 1, so the halves are `[6, 1]` and `[5]`. The first half sorts to `[1, 6]`. Merging `[1, 6]` with `[5]` takes 1, then 5, then 6, giving `[1, 5, 6]`.
