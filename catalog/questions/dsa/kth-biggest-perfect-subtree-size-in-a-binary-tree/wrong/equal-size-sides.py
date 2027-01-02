def kth_largest_perfect_subtree(root: TreeNode, k: int) -> int:
    # Wrong on purpose: a node counts as perfect when its two children have the same number of nodes.
    sizes = []

    def count(node):
        if node is None:
            return 0
        if node.left is None and node.right is None:
            size = 1
            sizes.append(size)
            return size
        left, right = count(node.left), count(node.right)
        size = left + right + 1
        if node.left is not None and node.right is not None and left == right:
            sizes.append(size)
        return size

    count(root)
    sizes.sort(reverse=True)
    return sizes[k - 1] if k <= len(sizes) else -1
