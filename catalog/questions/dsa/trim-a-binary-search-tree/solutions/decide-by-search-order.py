import sys


def trim_bst(root: TreeNode, low: int, high: int) -> TreeNode:
    sys.setrecursionlimit(max(sys.getrecursionlimit(), 10_100))
    if root is None:
        return None
    val = root.val
    # kept is the top of what is left of this part of the tree.
    if val < low:
        # Every node on the left is smaller still, so only the right side can hold values in range.
        kept = trim_bst(root.right, low, high)
    elif val > high:
        # Every node on the right is larger still.
        kept = trim_bst(root.left, low, high)
    else:
        root.left = trim_bst(root.left, low, high)
        root.right = trim_bst(root.right, low, high)
        kept = root
    return kept
