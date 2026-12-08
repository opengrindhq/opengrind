def check_orders(n: int, edges: list[list[int]], orders: list[list[int]]) -> list[bool]:
    results = []
    for order in orders:
        ok = len(order) == n
        pos = [-1] * n
        if ok:
            for i, item in enumerate(order):
                if pos[item] != -1:
                    ok = False
                    break
                pos[item] = i
        if ok:
            for a, b in edges:
                if pos[a] >= pos[b]:
                    ok = False
                    break
        results.append(ok)
    return results
