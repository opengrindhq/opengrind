def check_orders(n: int, edges: list[list[int]], orders: list[list[int]]) -> list[bool]:
    results = []
    for order in orders:
        ok = len(order) == n
        pos = [-1] * n  # pos[item] is where the item sits in this sequence; -1 means not seen yet
        if ok:
            for i, item in enumerate(order):
                if pos[item] != -1:  # a repeat, so some other item must be missing
                    ok = False
                    break
                pos[item] = i
        if ok:
            for a, b in edges:
                if pos[a] >= pos[b]:  # equal only when a is b, and that can't be satisfied either
                    ok = False
                    break
        results.append(ok)
    return results
