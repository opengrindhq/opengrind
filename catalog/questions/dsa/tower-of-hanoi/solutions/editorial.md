## Split around the largest disk

Call the disks by size, where 1 is the smallest. Pick rod 3 as the target (rod 2 works the same way). To move `n` disks from rod 1 to rod 3, the largest disk has to get from rod 1 to rod 3 at some point. It can only move when every other disk sits on the spare rod. So the plan has three steps:

1. Move the `n - 1` smaller disks from rod 1 to rod 2, the spare rod.
2. Move the largest disk from rod 1 to rod 3.
3. Move the `n - 1` smaller disks from rod 2 onto rod 3.

Steps 1 and 3 are the same problem on a smaller stack, so the function calls itself. The rods swap roles on each call: the spare rod becomes the target for one of the smaller stacks, and the other way round for the next. A stack of zero disks needs no moves, and that ends the calls.

Walk through `n = 3`. Moving 2 disks from rod 1 to rod 2 gives the moves [1,3], [1,2], [3,2]. Then the largest disk goes [1,3]. Then the 2 disks move from rod 2 to rod 3: [2,1], [2,3], [1,3]. That is seven moves in all, and every disk is placed on a larger one or on an empty rod.

The answer has `2^n - 1` moves, so the time is O(2^n), and the output is that size too. The call depth is `n`, so the extra space beyond the output is O(n).
