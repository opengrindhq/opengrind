def max_requests(timestamps: list[int], window: int) -> int:
    best = 0
    for start in timestamps:
        count = sum(1 for t in timestamps if start <= t <= start + window)
        best = max(best, count)
    return best
