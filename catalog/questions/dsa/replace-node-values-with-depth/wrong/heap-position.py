def replace_with_depth(nodes: list[int]) -> list[int]:
    # Wrong on purpose: reads the depth from the list position as if the tree were full.
    out = list(nodes)
    real = [slot for slot, value in enumerate(nodes) if value != -1]
    for pos in real:
        depth = (pos + 1).bit_length() - 1
        out[pos] = depth
    return out
