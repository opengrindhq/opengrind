## Fill slots in level order

In a level-order list the values come in the order the tree is read from the top down. So each value goes into the first empty child position that can hold it. A position is an empty child slot together with the open range it must fit. A left child of a node takes values below that node, and also stays inside whatever range the node itself was under.

Walk the list from the first value. Start with one slot for the root, with no limits. Take the front slot from the queue. If the value fits its range, it goes there and opens two new slots below it, a left and a right, each with its range cut at the value. If it does not fit, that position must be empty, because the next value in the list belongs to a later position. So the slot is dropped.

Walk through the example `[20, 9, 30, 5]`. The root is 20, with slots for values under 20 and over 20. The value 9 fits the left slot and opens two more, under 9 and between 9 and 20. The value 30 fits the right slot over 20. The value 5 fits the first slot under 9. The tree is 20, with 9 and 30 beneath it, and 5 under 9. Read in order, it gives 5, 9, 20, 30.

Each value takes one step to place, and each slot is dropped at most once. There are about 2n slots in total, so this is O(n) time and O(n) space. The inorder walk uses an explicit stack, so a long chain of nodes doesn't overflow the recursion limit.
