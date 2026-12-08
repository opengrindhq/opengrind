def min_equalize_cost(a: list[int], b: list[int]) -> int:
    # Wrong on purpose: prices each crossing pair at the smaller value, as in the fruit-basket version.
    from collections import Counter
    ca, cb = Counter(a), Counter(b)
    xs, ys = [], []
    for v in set(ca) | set(cb):
        d = ca[v] - cb[v]
        if d % 2:
            return -1
        if d > 0:
            xs += [v] * (d // 2)
        elif d < 0:
            ys += [v] * (-d // 2)
    xs.sort()
    ys.sort()
    return sum(min(x, y) for x, y in zip(xs, ys))
