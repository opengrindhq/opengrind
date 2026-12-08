def replace_with_depth(nodes: list[int]) -> list[int]:
    # Wrong on purpose: reads the depth from the list position as if the tree were full.
    return [(-1 if v == -1 else (i + 1).bit_length() - 1) for i, v in enumerate(nodes)]
