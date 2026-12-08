import sys


def trim_bst(root: TreeNode, low: int, high: int) -> TreeNode:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    if root is None:
        return None
    if root.val < low:
        # Every node on the left is smaller still, so only the right side can hold values in range.
        return trim_bst(root.right, low, high)
    if root.val > high:
        return trim_bst(root.left, low, high)
    root.left = trim_bst(root.left, low, high)
    root.right = trim_bst(root.right, low, high)
    return root
