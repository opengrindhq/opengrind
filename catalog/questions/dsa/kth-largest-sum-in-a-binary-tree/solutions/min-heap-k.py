import heapq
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
    top = []  # the k largest totals so far; top[0] is the smallest of them
    for total in totals:
        if len(top) < k:
            heapq.heappush(top, total)
        elif total > top[0]:
            heapq.heapreplace(top, total)
    return top[0]
