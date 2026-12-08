def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    # Wrong on purpose: assumes a parent always has a smaller number than its child.
    a, b = p, q
    while a != b:
        if a > b:
            a = parent[a]
        else:
            b = parent[b]
    return a
