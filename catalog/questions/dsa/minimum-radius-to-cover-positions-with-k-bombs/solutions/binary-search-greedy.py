def min_radius(positions: list[int], k: int) -> int:
    pts = sorted(positions)
    n = len(pts)

    def place_bombs(r: int) -> list[int]:
        bombs = []
        i = 0
        while i < n:
            bomb = pts[i] + r  # as far right as a bomb can go and still hit the leftmost enemy left
            bombs.append(bomb)
            reach = bomb + r
            while i < n and pts[i] <= reach:
                i += 1
        return bombs

    lo, hi = 0, pts[-1] - pts[0]
    while lo < hi:
        mid = (lo + hi) // 2
        bombs = place_bombs(mid)
        if len(bombs) <= k:
            hi = mid  # mid works, so every bigger power does too; mid may still be the smallest
        else:
            lo = mid + 1  # mid is too small, so every smaller power is too
    return lo
