def replace_with_depth(nodes: list[int]) -> list[int]:
    # Wrong on purpose: takes the newest waiting node, so the next two slots go to the wrong parent.
    out = list(nodes)
    waiting = [(0, 0)]
    next_slot = 1
    while waiting:
        pos, depth = waiting.pop()
        out[pos] = depth
        for slot in (next_slot, next_slot + 1):
            if slot < len(nodes) and nodes[slot] != -1:
                waiting.append((slot, depth + 1))
        next_slot += 2
    return out
