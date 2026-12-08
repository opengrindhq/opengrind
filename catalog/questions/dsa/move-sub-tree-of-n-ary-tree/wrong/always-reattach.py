def move_subtree(parent: list[int], p: int, q: int) -> list[int]:
    # Wrong on purpose: always hang p under q, without checking whether q is inside p's subtree.
    result = parent[:]
    result[p] = q
    return result
