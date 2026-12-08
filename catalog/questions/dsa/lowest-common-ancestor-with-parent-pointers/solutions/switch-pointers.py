def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    a, b = p, q
    while a != b:
        # Stepping past the root restarts a pointer at the other node, so both walk depth(p) + depth(q) steps.
        a = q if a == -1 else parent[a]
        b = p if b == -1 else parent[b]
    return a
