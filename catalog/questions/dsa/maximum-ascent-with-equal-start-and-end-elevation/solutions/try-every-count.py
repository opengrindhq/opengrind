def max_ascent(days: int, up: int, down: int) -> int:
    best = 0
    for ups in range(days + 1):
        total = ups * up
        if total % down == 0 and ups + total // down <= days:
            best = max(best, total)
    return best
