MOD = 1000000007


def mirror_product_sum(root):
    if root is None:
        return 0
    total = root.val * root.val % MOD
    # Each pair is a node and its mirror, and both nodes add their product, so a pair adds twice.
    pairs = []
    if root.left is not None and root.right is not None:
        pairs.append((root.left, root.right))
    while pairs:
        a, b = pairs.pop()
        product = a.val * b.val
        total = (total + 2 * product) % MOD
        if a.left is not None and b.right is not None:
            pairs.append((a.left, b.right))
        if a.right is not None and b.left is not None:
            pairs.append((a.right, b.left))
    return total
