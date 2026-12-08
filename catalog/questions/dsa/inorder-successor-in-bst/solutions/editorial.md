## Collect the values in order, then take the next one

Walk the whole tree, left side first, then the node, then the right side. The nodes come out from smallest value to largest. Find `p` in that list and return the node after it, or null if `p` is last. This is correct and easy to check. It visits every node, so the time is O(n) and the space is O(n). With up to 10000 nodes it runs fast, so it is an honest first answer.

## Search from the root, keeping the last bigger node

Start at the root and walk toward `p`'s value. At a node bigger than `p`, record it as the candidate and move left, because a smaller bigger value might sit there. At a node that is not bigger, move right. When the walk runs out, the candidate is the answer.

This works for both cases. If `p` has a right subtree, the walk goes right at `p` and then turns left through that subtree, recording each bigger node it passes, so it ends on the smallest bigger value there. If `p` has no right subtree, the walk ends at `p`, and the candidate is the last ancestor where it turned left. Time O(h), where h is the height, and space O(1).

Take the tree `[10, 5, 15, null, null, 12, 20]` with `p` = 12. The walk starts at 10. Since 10 is not bigger than 12, it goes right to 15. Fifteen is bigger, so it becomes the candidate, and the walk goes left to 12. That node equals `p`, so it goes right, which is empty. The answer is 15.

The walk never has to search `p`'s right subtree on its own, because it is the same walk that reaches `p`.
