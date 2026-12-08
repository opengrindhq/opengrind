def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    a = p
    while a != -1:
        b = q
        while b != -1:
            if b == a:
                return a
            b = parent[b]
        a = parent[a]
    return -1
