def min_radius(positions: list[int], k: int) -> int:
    # Wrong on purpose: each bomb stands on the leftmost enemy left, so it reaches only `r` past that enemy.
    pts = sorted(positions)
    n = len(pts)

    def bombs_needed(r: int) -> int:
        count = 0
        i = 0
        while i < n:
            bomb = pts[i]
            count += 1
            reach = bomb + r
            while i < n and pts[i] <= reach:
                i += 1
        return count

    lo, hi = 0, pts[-1] - pts[0]
    while lo < hi:
        mid = (lo + hi) // 2
        if bombs_needed(mid) <= k:
            hi = mid
        else:
            lo = mid + 1
    return lo
