def max_requests(timestamps: list[int], window: int) -> int:
    times = sorted(timestamps)
    left = 0
    best = 0
    for right in range(len(times)):
        while times[right] - times[left] > window:
            left += 1
        best = max(best, right - left + 1)
    return best
