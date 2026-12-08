def max_requests(timestamps: list[int], window: int) -> int:
    # Wrong on purpose: slides over the input in the order it arrived, without sorting.
    left = 0
    best = 0
    for right in range(len(timestamps)):
        while timestamps[right] - timestamps[left] > window:
            left += 1
        best = max(best, right - left + 1)
    return best
