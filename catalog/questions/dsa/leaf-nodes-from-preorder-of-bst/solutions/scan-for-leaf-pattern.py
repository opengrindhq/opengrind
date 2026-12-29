def leaf_nodes(preorder: list[int]) -> list[int]:
    leaves = []
    for i in range(len(preorder) - 2):
        value, first, second = preorder[i], preorder[i + 1], preorder[i + 2]
        # A node with -1 in both entries after it has no children.
        if value != -1 and first == -1 and second == -1:
            leaves.append(value)
    return leaves
