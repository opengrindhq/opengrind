def verify_preorder(preorder: list[int]) -> bool:
    # Wrong on purpose: assumes a valid listing never goes down.
    return all(a < b for a, b in zip(preorder, preorder[1:]))
