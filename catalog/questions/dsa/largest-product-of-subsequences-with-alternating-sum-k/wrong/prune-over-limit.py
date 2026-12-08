def max_product(nums: list[int], k: int, limit: int) -> int:
    # Wrong on purpose: a partial subsequence whose product is already over the limit is dropped for good,
    # so a 0 that comes later can never turn it into a valid product of 0.
    OFF = 1800
    cur: dict[tuple[int, int], int] = {}
    for v in nums:
        ext: dict[tuple[int, int], int] = {}
        if v <= limit:
            ext[(1, v)] = 1 << (OFF + v)
        for (par, p), bits in cur.items():
            q = p * v
            if q > limit:
                continue
            key = (1 - par, q)
            moved = bits << v if par == 0 else bits >> v
            ext[key] = ext.get(key, 0) | moved
        for key, bits in ext.items():
            cur[key] = cur.get(key, 0) | bits

    target = OFF + k
    best = -1
    if 0 <= target <= 2 * OFF:
        for (par, p), bits in cur.items():
            if (bits >> target) & 1:
                best = max(best, p)
    return best
