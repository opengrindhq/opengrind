from collections import deque


def kth_largest_level_sum(root: TreeNode, k: int) -> int:
    # Wrong on purpose: repeated totals are dropped before ranking.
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
    unique = sorted(set(totals), reverse=True)
    if len(unique) < k:
        return -1
    return unique[k - 1]
