## Test every subtree on its own

Take each node in turn and check every node under it. If they all hold the node's value, count that subtree. The check for one node walks its whole subtree, so the work adds up to about n squared for n nodes. With at most 1000 nodes that is still quick, so this is a fine first answer to say out loud. Time O(n^2), space O(h), where h is the height.

## Answer from the leaves up

A subtree is univalue when its two children are univalue and each child that exists holds the node's value. So every call can answer one question: is my subtree univalue? The call asks its children first, then compares the node with them. If it is univalue, add one to the count.

Walk the tree `[2, 2, 3, 2, 2, null, 3]`. The leaves at positions 3, 4 and 6 return true and each adds one, giving 3. The node at position 1 has two children both holding 2, so it returns true and adds one, giving 4. The node at position 2 holds 3 with one child 3, so it returns true and adds one, giving 5. The root holds 2 but has a 3 under it, so it returns false and adds nothing. The answer is 5.

Each node is visited once and does one comparison, so the time is O(n). The space is O(h) for the calls on the way down.
