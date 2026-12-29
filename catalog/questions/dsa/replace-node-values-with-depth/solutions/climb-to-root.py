def replace_with_depth(nodes: list[int]) -> list[int]:
    out = list(nodes)
    # Slots of the real nodes, in list order. Real node number k owns slots 2k + 1 and 2k + 2.
    real = [slot for slot, value in enumerate(nodes) if value != -1]
    for pos in real:
        path = [pos]
        while path[-1] != 0:
            path.append(real[(path[-1] - 1) // 2])
        depth = len(path) - 1
        out[pos] = depth
    return out
