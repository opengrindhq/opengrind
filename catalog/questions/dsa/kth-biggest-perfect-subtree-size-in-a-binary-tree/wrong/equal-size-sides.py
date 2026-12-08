def kth_largest_perfect_subtree(root: TreeNode, k: int) -> int:
    # Wrong on purpose: a node counts as perfect when its two children have the same number of nodes.
    sizes = []

    def count(node):
        if node is None:
            return 0
        if node.left is None and node.right is None:
            sizes.append(1)
            return 1
        left, right = count(node.left), count(node.right)
        if node.left is not None and node.right is not None and left == right:
            sizes.append(left + right + 1)
        return left + right + 1

    count(root)
    sizes.sort(reverse=True)
    return sizes[k - 1] if k <= len(sizes) else -1
