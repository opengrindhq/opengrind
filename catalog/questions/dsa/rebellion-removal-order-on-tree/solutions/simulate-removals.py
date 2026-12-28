def remove_order(parent: list[int], rebellious: list[int]) -> list[int]:
    n = len(parent)
    par = parent[:]
    kids = [set() for _ in range(n)]
    for v in range(1, n):
        kids[par[v]].add(v)
    gone = [False] * n
    order = []
    while True:
        loyal_kids = [sum(rebellious[c] == 0 for c in kids[x]) for x in range(n)]
        pick = -1
        for v in range(1, n):
            if not gone[v] and rebellious[v] == 1 and loyal_kids[v] == 0:
                pick = v
                break
        if pick == -1:
            return order
        order.append(pick)
        gone[pick] = True
        up = par[pick]
        moved = kids[pick]
        kids[pick] = set()
        kids[up].discard(pick)
        for c in moved:
            par[c] = up
            kids[up].add(c)
