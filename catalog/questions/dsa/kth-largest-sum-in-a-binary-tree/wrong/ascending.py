from collections import deque


def kth_largest_level_sum(root: TreeNode, k: int) -> int:
    # Wrong on purpose: sorts smallest first, so position k is the k-th smallest total.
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
    totals.sort()
    return totals[k - 1]
