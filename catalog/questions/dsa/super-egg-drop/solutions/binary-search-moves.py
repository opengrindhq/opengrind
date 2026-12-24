def super_egg_drop(k: int, n: int) -> int:
    lo, hi = 1, n
    while lo < hi:
        mid = (lo + hi) // 2
        # Floors settled with mid drops: the sum of C(mid, i) for i from 1 to k.
        floors, ways = 0, 1
        for i in range(1, min(k, mid) + 1):
            ways = ways * (mid - i + 1) // i  # C(mid, i): which i of the drops break an egg
            floors += ways
            if floors >= n:
                break
        if floors >= n:
            hi = mid
        else:
            lo = mid + 1
    return lo
