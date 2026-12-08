def flip_match_voyage(root: TreeNode, voyage: list[int]) -> list[int]:
    flips = []
    position = 0

    def walk(node: TreeNode) -> bool:
        nonlocal position
        if node is None:
            return True
        # The walk must reach this node at the next place in the voyage.
        if node.val != voyage[position]:
            return False
        position += 1
        # Only a present left child that is not next forces a flip; with no fitting child, the walk fails below.
        if node.left is not None and node.left.val != voyage[position]:
            flips.append(node.val)
            node.left, node.right = node.right, node.left
        return walk(node.left) and walk(node.right)

    if not walk(root):
        return [-1]
    return flips
