def flip_match_voyage(root: TreeNode, voyage: list[int]) -> list[int]:
    # Wrong on purpose: flips whenever the left child is not next, and never checks that the walk matches.
    flips = []
    position = 0

    def walk(node: TreeNode) -> None:
        nonlocal position
        if node is None:
            return
        position += 1
        if node.left is not None and position < len(voyage) and node.left.val != voyage[position]:
            flips.append(node.val)
            node.left, node.right = node.right, node.left
        walk(node.left)
        walk(node.right)

    walk(root)
    return flips
