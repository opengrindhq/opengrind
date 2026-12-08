## Walk one path toward the target

Start at the root and treat it as the best value so far. At each node, compare its distance to the target with the best distance so far. If it is closer, or equally close and smaller, it becomes the best. Then step to the left child if the target is smaller than the node's value, and to the right child otherwise. Stop when there is no child to step to. Return the best value.

Why one path is enough: the closest stored value to a target is always one of the two values that sit just on either side of it. Those two are on the path the search follows, because every step either goes toward the target or toward the value that bounds it. Any node off that path is farther from the target than one of the nodes on it.

Each step goes down one level, so time is O(h), where h is the height of the tree. In a balanced tree that is about log n, and in a tree that is one long chain it is n. Space is O(1), since the walk is a loop and not recursion. A tree of 10,000 nodes is at most 10,000 steps.

Walkthrough with example 2: the tree is `[10, 5, 15, null, null, 12, 20]` and the target is 13. Start with 10, which is 3 away, so it is the best. The target is bigger, so move right to 15. It is 2 away, which is closer, so 15 is the best. The target is smaller than 15, so move left to 12. It is 1 away, which is closer, so 12 is the best. There is no child below 12, so the answer is 12.
