def remove_order(parent: list[int], rebellious: list[int]) -> list[int]:
    n = len(parent)
    par = parent[:]
    kids = [set() for _ in range(n)]
    for v in range(1, n):
        kids[par[v]].add(v)
    gone = [False] * n
    order = []
    while True:
        pick = -1
        for v in range(1, n):
            if not gone[v] and rebellious[v] == 1 and all(rebellious[c] == 1 for c in kids[v]):
                pick = v
                break
        if pick == -1:
            return order
        order.append(pick)
        gone[pick] = True
        up = par[pick]
        kids[up].discard(pick)
        for c in kids[pick]:
            par[c] = up
            kids[up].add(c)
        kids[pick] = set()
