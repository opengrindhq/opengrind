def check_orders(n: int, edges: list[list[int]], orders: list[list[int]]) -> list[bool]:
    # Wrong on purpose: only dependencies between items that appear are checked, so missing items pass.
    results = []
    for order in orders:
        pos = {}
        for i, item in enumerate(order):
            pos[item] = i
        ok = True
        for a, b in edges:
            if a in pos and b in pos and pos[a] >= pos[b]:
                ok = False
        results.append(ok)
    return results
