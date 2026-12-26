MOD = 10**9 + 7


def piece_total(top: TreeNode) -> int:
    total = 0
    stack = [top]
    while stack:
        node = stack.pop()
        total += node.val
        if node.left:
            stack.append(node.left)
        if node.right:
            stack.append(node.right)
    return total


def max_product(root: TreeNode) -> int:
    whole = piece_total(root)
    best = 0
    waiting = [root]
    while waiting:
        above = waiting.pop()
        for below in (above.left, above.right):
            if below is not None:
                waiting.append(below)
                # Cut the edge above this node, and walk everything under the cut from scratch.
                piece = piece_total(below)
                rest = whole - piece
                product = piece * rest
                best = max(best, product)
    return best % MOD
