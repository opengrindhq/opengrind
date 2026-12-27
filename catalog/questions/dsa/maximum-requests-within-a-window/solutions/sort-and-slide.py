def max_requests(timestamps: list[int], window: int) -> int:
    times = sorted(timestamps)
    left = 0
    best = 0
    for right in range(len(times)):
        span = times[right] - times[left]
        while span > window:  # too far for times[left], and later times are farther still
            left += 1
            span = times[right] - times[left]
        count = right - left + 1
        best = max(best, count)
    return best
