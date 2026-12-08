## Rescan for the largest pile

For each of the k operations, look through every pile for the largest one, and remove half of it, rounded down. Then add up what is left.

Taking the largest pile each time is the right rule, so this gives the correct answer. But each operation scans all the piles. With a hundred thousand piles and a hundred thousand operations, that is far too much work. O(n · k) time, O(n) space.

## Max-heap of the pile sizes

Put every pile into a max-heap, so the largest pile is always on top. For each operation, take the top, which is the pile that removes the most stones now. Remove half of it, rounded down, and put the remaining size back into the heap. When the operations are finished, the answer is the sum of the sizes left in the heap.

Walk through `piles = [6, 3, 8]` with `k = 2`. The heap starts with 8 on top. The first operation removes 4 from the 8, which leaves 4 and goes back in. The top is now 6. The second operation removes 3 from the 6, leaving 3. The heap holds 3, 3 and 4, so the answer is 10.

Each operation is one removal and one insertion, each costing O(log n), and building the heap costs O(n). The total is O((n + k) log n) time and O(n) space.
