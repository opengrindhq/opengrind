def count_pairs(root, distance: int) -> int:
    pairs = 0

    def traverse(node):
        nonlocal pairs
        if not node:
            return
        if node.left and node.right:
            if not node.left.left and not node.left.right and not node.right.left and not node.right.right:
                if 2 <= distance:
                    pairs += 1
        traverse(node.left)
        traverse(node.right)

    traverse(root)
    return pairs
