## Move the last node to the front, k times

The simplest idea is to do one shift, then repeat it. A single shift finds the last node, unlinks it, and puts it in front of the head. Doing that k times gives the answer.

It is correct, but it is slow when k is large. Each shift walks the whole list, so the total is O(k × n) time and O(1) space. With k up to two billion, it cannot finish.

## Count the nodes, close a ring, and cut it

Shifts repeat every time the shift reaches the length of the list. So only `k % n` matters, where n is the number of nodes. If that is zero, the list is unchanged.

Otherwise, count the nodes and keep the last one. Join the last node to the head, so the list becomes a ring. The new last node is the one `n - shift - 1` steps from the head. Its next node is the new head. Cut the ring after the new last node, and return the new head.

Take `[2, 7, 4, 1, 8]` with `k = 7`. The count is 5, so the shift is 7 % 5 = 2. Walk 5 - 2 - 1 = 2 steps: the new last node is 4. Its next node, 1, is the new head. The ring is cut after 4, which gives `[1, 8, 2, 7, 4]`.

This takes O(n) time and O(1) space.
