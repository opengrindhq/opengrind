## Simulate the swaps

Walk down the levels. For each level, read its values, sort a copy, then go left to right. Wherever a position holds the wrong value, find the position of the value it needs and swap the two. Each swap fixes one position, and the count of swaps is the answer for that level. Every search for the needed value scans the level again, so a level of m nodes costs O(m²). A level can hold a large share of the tree (the bottom level of a full-looking tree with 100,000 nodes holds about 34,000 nodes), so this is O(n²) time overall in the worst case, O(n) space.

## Count the trails

Within one level, the values need to move around. Think of each position as pointing to the position its value belongs to. Those pointers split into trails that loop back on themselves. A loop of c positions can be sorted with c minus 1 swaps, because each swap puts one value in place and shortens the loop by one. Loops don't help each other, so the answer for a level is its size minus its number of loops.

To count loops, sort the indices by value. Then walk from each unvisited position, marking it, until the walk returns to its start. Add (loop length minus 1) for each loop.

Take the bottom level of the third example, `[3, 1, 2]`. Position 0 holds 3, which belongs at position 2. Position 2 holds 2, which belongs at position 1. Position 1 holds 1, which belongs at position 0. That is one loop of three positions, so 2 swaps: 3 and 1 give `[1, 3, 2]`, then 3 and 2 give `[1, 2, 3]`.

Every node is visited once in the walk, and the sort of each level dominates, so the whole method is O(n log n) time and O(n) space.
