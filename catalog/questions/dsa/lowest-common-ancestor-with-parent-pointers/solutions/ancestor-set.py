def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    seen = set()
    while p != -1:
        seen.add(p)
        p = parent[p]
    while q not in seen:
        q = parent[q]
    return q
