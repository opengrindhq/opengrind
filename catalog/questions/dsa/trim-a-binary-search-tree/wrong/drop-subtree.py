import sys


def trim_bst(root: TreeNode, low: int, high: int) -> TreeNode:
    # Wrong on purpose: a node outside the range is dropped together with everything under it.
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    if root is None:
        return None
    if root.val < low or root.val > high:
        kept = None
    else:
        root.left = trim_bst(root.left, low, high)
        root.right = trim_bst(root.right, low, high)
        kept = root
    return kept
