def max_requests(timestamps: list[int], window: int) -> int:
    best = 0
    for start in timestamps:
        end = start + window  # the last time this window still covers
        count = 0
        for t in timestamps:
            if start <= t <= end:
                count += 1
        best = max(best, count)
    return best
