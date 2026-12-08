def verify_preorder(preorder: list[int]) -> bool:
    # Wrong on purpose: checks only the split at the root, and never looks inside either side.
    root = preorder[0]
    split = 1
    while split < len(preorder) and preorder[split] < root:
        split += 1
    return all(value > root for value in preorder[split:])
