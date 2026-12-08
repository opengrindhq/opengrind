## Meet, then count around the loop

Put two pointers at the head. Move the slow one a node per step and the fast one two nodes per step. If the list ends, there is no loop and the answer is `0`.

If there is a loop, the fast pointer gains one node on the slow pointer each step, so the two must meet inside the loop. Stop at the meeting node. Then walk from its next node, counting one node per step, until you reach the meeting node again. That count is the loop's length.

Take the list 1, 2, 3, 4, 5, where 5 links back to the node holding 3. The slow pointer goes 2, 3, 4 and the fast pointer goes 3, 5, 4, so they meet at the node holding 4 after three steps. From there the loop reads 5, 3, 4, back to the meeting node. The count is 3.

Time is O(n): the first pass visits each node at most a few times. Space is O(1), since only two pointers and a counter are kept.
