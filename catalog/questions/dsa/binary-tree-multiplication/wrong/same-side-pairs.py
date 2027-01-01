MOD = 1000000007


def mirror_product_sum(root):
    # Wrong on purpose: left children are paired with left children, not with right ones.
    if root is None:
        return 0
    total = root.val * root.val % MOD
    pairs = []
    if root.left is not None and root.right is not None:
        pairs.append((root.left, root.right))
    while pairs:
        a, b = pairs.pop()
        total = (total + 2 * a.val * b.val) % MOD
        if a.left is not None and b.left is not None:
            pairs.append((a.left, b.left))
        if a.right is not None and b.right is not None:
            pairs.append((a.right, b.right))
    return total
