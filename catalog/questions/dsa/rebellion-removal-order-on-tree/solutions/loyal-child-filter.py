def remove_order(parent: list[int], rebellious: list[int]) -> list[int]:
    n = len(parent)
    has_loyal_child = [False] * n
    for v in range(1, n):
        if rebellious[v] == 0:
            has_loyal_child[parent[v]] = True
    order = []
    for v in range(1, n):
        if rebellious[v] == 1 and not has_loyal_child[v]:
            order.append(v)
    return order
