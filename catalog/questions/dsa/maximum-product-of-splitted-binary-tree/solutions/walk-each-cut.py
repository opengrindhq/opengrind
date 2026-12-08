MOD = 10**9 + 7


def subtree_sum(top: TreeNode) -> int:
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
    whole = subtree_sum(root)
    best = 0
    stack = [root]
    while stack:
        node = stack.pop()
        for child in (node.left, node.right):
            if child is not None:
                stack.append(child)
                part = subtree_sum(child)
                best = max(best, part * (whole - part))
    return best % MOD
