MOD = 1000000007


def mirror_product_sum(root):
    # Wrong on purpose: each mirror pair is added once, not twice.
    if root is None:
        return 0
    total = root.val * root.val % MOD
    pairs = []
    if root.left is not None and root.right is not None:
        pairs.append((root.left, root.right))
    while pairs:
        a, b = pairs.pop()
        total = (total + a.val * b.val) % MOD
        if a.left is not None and b.right is not None:
            pairs.append((a.left, b.right))
        if a.right is not None and b.left is not None:
            pairs.append((a.right, b.left))
    return total
