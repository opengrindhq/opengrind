def min_moves(a: list[int]) -> int:
    def options(x):
        return [(0, 0), (-x, 1), (x, 1)]
    prev = options(a[0])
    for x in a[1:]:
        cur = []
        for value, cost in options(x):
            cheapest = min((pc for pv, pc in prev if pv < value), default=None)
            if cheapest is not None:
                cur.append((value, cheapest + cost))
        if not cur:
            return -1
        prev = cur
    return min(c for _, c in prev)
