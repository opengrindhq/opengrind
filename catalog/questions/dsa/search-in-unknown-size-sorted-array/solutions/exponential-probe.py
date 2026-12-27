def contains_value(values: list[int], k: int) -> int:
    def at(i):
        try:
            return values[i]
        except IndexError:
            return None

    first = at(0)
    if first == k:
        return 1
    if first > k:
        return 0
    lo, hi = 0, 1
    while True:
        value = at(hi)
        if value is None or value >= k:  # past the end counts as too big
            break
        lo = hi
        hi *= 2
    while hi - lo > 1:
        mid = (lo + hi) // 2
        value = at(mid)
        if value is not None and value < k:
            lo = mid
        else:
            hi = mid
    return 1 if at(hi) == k else 0
