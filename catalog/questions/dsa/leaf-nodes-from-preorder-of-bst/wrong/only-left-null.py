def leaf_nodes(preorder: list[int]) -> list[int]:
    # Wrong on purpose: only the token right after a value is checked.
    leaves = []
    for i in range(len(preorder) - 1):
        if preorder[i] != -1 and preorder[i + 1] == -1:
            leaves.append(preorder[i])
    return leaves
