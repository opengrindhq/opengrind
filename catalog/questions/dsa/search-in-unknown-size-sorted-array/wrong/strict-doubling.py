def contains_value(values: list[int], k: int) -> int:
    # Wrong on purpose: the doubling stops only when a value is greater than k.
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
        v = at(hi)
        if v is None or v > k:
            break
        lo = hi
        hi *= 2
    while hi - lo > 1:
        mid = (lo + hi) // 2
        v = at(mid)
        if v is not None and v < k:
            lo = mid
        else:
            hi = mid
    return 1 if at(hi) == k else 0
