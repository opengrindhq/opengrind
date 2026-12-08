def leaf_nodes(preorder: list[int]) -> list[int]:
    leaves = []
    for i in range(len(preorder) - 2):
        # A value whose two tokens after it are both -1 has no children.
        if preorder[i] != -1 and preorder[i + 1] == -1 and preorder[i + 2] == -1:
            leaves.append(preorder[i])
    return leaves
