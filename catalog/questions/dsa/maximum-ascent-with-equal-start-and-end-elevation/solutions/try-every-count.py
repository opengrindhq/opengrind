def max_ascent(days: int, up: int, down: int) -> int:
    best = 0
    for ups in range(days + 1):
        total = ups * up
        downs = total // down
        rest = total % down  # metres still above the start
        used = ups + downs
        if rest == 0 and used <= days:
            best = max(best, total)
    return best
