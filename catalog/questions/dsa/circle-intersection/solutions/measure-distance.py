def circle_intersections(cases: list[list[int]]) -> list[str]:
    out = []
    for x1, y1, x2, y2, r1, r2 in cases:
        dx = abs(x1 - x2)
        dy = abs(y1 - y2)
        d2 = dx * dx + dy * dy
        down = whole_root(d2, dx + dy)
        up = down if down * down == d2 else down + 1
        nearest = abs(r1 - r2)
        farthest = r1 + r2
        answer = 'YES' if nearest <= down and up <= farthest else 'NO'
        out.append(answer)
    return out


def whole_root(square: int, high: int) -> int:
    """The largest whole number whose square is at most `square`. It is never above `high`."""
    low = 0
    while low < high:
        mid = (low + high + 1) // 2
        if mid <= square // mid:
            low = mid
        else:
            high = mid - 1
    return low
