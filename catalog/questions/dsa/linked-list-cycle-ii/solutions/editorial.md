## Look back along the walk

Walk the list from the head. For each node, walk from the head again and check whether that node appeared earlier. The first node that did is the loop's first node. This is correct, but every node costs a walk back to the head, so a list of ten thousand nodes takes about fifty million steps. O(n²) time, O(1) space.

## Remember every node

Walk the list once and keep each node in a set. The first node that is already in the set is the loop start. O(n) time and O(n) space, because the set holds every node.

## Two runners, then a restart

Move a slow pointer one step and a fast pointer two steps each round. The fast one must catch the slow one inside the loop, if there is a loop. Once they meet, put one pointer back at the head and move both one step at a time. They meet at the loop start.

Take example 1, with values 5, 8, 13, 21 and the last node linking back to 13. The slow pointer goes to 8 and the fast to 13. Next round the slow pointer is at 13, and the fast pointer has gone 21 and back to 13, so they meet at 13. Restart one pointer at 5. Step once: 8 and 21. Step again: 13 and 13. They meet at 13, which is the answer.

The two loops over the list take O(n) time in total and O(1) space, since only two pointers are kept.
