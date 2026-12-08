def min_moves(a: list[int]) -> int:
    # Wrong on purpose: at each index take the cheapest move that keeps the values rising, never looking back.
    prev = float('-inf')
    total = 0
    for x in a:
        ok = [(cost, value) for value, cost in [(0, 0), (-x, 1), (x, 1)] if value > prev]
        if not ok:
            return -1
        cost, prev = min(ok)
        total += cost
    return total
