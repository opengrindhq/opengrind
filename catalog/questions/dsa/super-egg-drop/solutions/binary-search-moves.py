def super_egg_drop(k: int, n: int) -> int:
    def covers(moves: int) -> bool:
        # Floors settled with this many drops: the sum of C(moves, i) for i from 1 to k.
        total, term = 0, 1
        for i in range(1, min(k, moves) + 1):
            term = term * (moves - i + 1) // i
            total += term
            if total >= n:
                return True
        return False

    lo, hi = 1, n
    while lo < hi:
        mid = (lo + hi) // 2
        if covers(mid):
            hi = mid
        else:
            lo = mid + 1
    return lo
