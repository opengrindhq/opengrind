def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    # Wrong on purpose: moves both up together from different depths, and a pointer that reaches the root waits there.
    a, b = p, q
    while a != b:
        if parent[a] != -1:
            a = parent[a]
        if parent[b] != -1:
            b = parent[b]
    return a
