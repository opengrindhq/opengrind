from collections import deque


def kth_largest_level_sum(root: TreeNode, k: int) -> int:
    totals = []
    level = deque([root])
    while level:
        total = 0
        for _ in range(len(level)):
            node = level.popleft()
            total += node.val
            if node.left is not None:
                level.append(node.left)
            if node.right is not None:
                level.append(node.right)
        totals.append(total)
    if len(totals) < k:
        return -1
    for t in totals:
        bigger = sum(1 for u in totals if u > t)
        at_least = sum(1 for u in totals if u >= t)
        # The totals equal to t fill the places after bigger, up to at_least.
        if bigger < k <= at_least:
            return t
    return -1
