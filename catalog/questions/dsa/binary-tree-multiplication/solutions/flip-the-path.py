MOD = 1000000007


def mirror_product_sum(root):
    if root is None:
        return 0
    total = 0
    # Each node waits with the moves that reach it from the root.
    todo = [(root, "")]
    while todo:
        node, path = todo.pop()
        # Follow the same moves with left and right swapped.
        mirror = root
        for move in path:
            mirror = mirror.right if move == "L" else mirror.left
        product = node.val * mirror.val
        total = (total + product) % MOD
        if node.right is not None:
            todo.append((node.right, path + "R"))
        if node.left is not None:
            todo.append((node.left, path + "L"))
    return total
