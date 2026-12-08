## Find the split point

Both keys are in a binary search tree, so at any node you know which side each key lies on. Let `low` be the smaller key and `high` the larger. While the current node's value is outside the range from `low` to `high`, both keys lie on the same side of it, so step to that side. The first node whose value falls inside the range is the split point. Both keys sit at or below it, and one of them may be the node itself.

## Count the steps

From the split point, walk down toward `low` and count the steps until you land on it. Do the same toward `high`. The answer is the two counts added together. The steps above the split point are shared by both paths, so they are not counted.

On the first example, the keys are 4 and 13. The root, 8, lies between them, so it is the split point. Walking from 8 to 4 takes 8, 3, 6, 4: 3 steps. Walking from 8 to 13 takes 8, 10, 14, 13: 3 steps. The distance is 3 plus 3, which is 6. That matches 5 nodes between them plus 1.

## The tempting wrong idea

Adding each key's depth from the root counts the shared steps above the split point twice. On a tree with 4 at the root, 2 and 6 below it, and 1 and 3 below 2, the keys 1 and 3 have depths 2 and 2, which add to 4. The true distance is 2.

## Complexity

The walk visits each node on at most two paths, so the time is O(h), where h is the height of the tree. That is O(log n) for a balanced tree and O(n) for a lopsided one. The space is O(1), since only a few pointers are kept.
