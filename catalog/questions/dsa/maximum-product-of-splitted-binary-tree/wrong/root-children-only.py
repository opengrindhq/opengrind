MOD = 10**9 + 7


def tree_sum(top: TreeNode) -> int:
    total = 0
    stack = [top]
    while stack:
        node = stack.pop()
        total += node.val
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
    return total


def max_product(root: TreeNode) -> int:
    # Wrong on purpose: only the two edges that leave the root are tried.
    whole = tree_sum(root)
    best = 0
    for child in (root.left, root.right):
        if child is not None:
            part = tree_sum(child)
            best = max(best, part * (whole - part))
    return best % MOD
