def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    a, b = p, q
    while a != b:
        # After a move past the root, a pointer starts again at the other node, so both make the same two climbs.
        a = q if a == -1 else parent[a]
        b = p if b == -1 else parent[b]
    return a
