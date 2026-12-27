def max_requests(timestamps: list[int], window: int) -> int:
    # Wrong on purpose: slides over the input in the order it arrived, without sorting.
    left = 0
    best = 0
    for right in range(len(timestamps)):
        span = timestamps[right] - timestamps[left]
        while span > window:
            left += 1
            span = timestamps[right] - timestamps[left]
        count = right - left + 1
        best = max(best, count)
    return best
