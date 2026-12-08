def lowest_common_ancestor(parent: list[int], p: int, q: int) -> int:
    def depth(v):
        d = 0
        while parent[v] != -1:
            v = parent[v]
            d += 1
        return d

    dp, dq = depth(p), depth(q)
    while dp > dq:
        p = parent[p]
        dp -= 1
    while dq > dp:
        q = parent[q]
        dq -= 1
    while p != q:
        p = parent[p]
        q = parent[q]
    return p
