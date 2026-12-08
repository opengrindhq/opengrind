import sys


def trim_bst(root: TreeNode, low: int, high: int) -> TreeNode:
    # Wrong on purpose: the two sides are swapped, so a root below the range keeps its left side.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    if root is None:
        return None
    if root.val < low:
        return trim_bst(root.left, low, high)
    if root.val > high:
        return trim_bst(root.right, low, high)
    root.left = trim_bst(root.left, low, high)
    root.right = trim_bst(root.right, low, high)
    return root
