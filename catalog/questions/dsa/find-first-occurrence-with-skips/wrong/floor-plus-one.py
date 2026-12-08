def find_first(heights: list[int], k: int, h: int) -> int:
    # Wrong on purpose: jump by the gap divided by k, rounded down, plus one.
    i = 0
    n = len(heights)
    while i < n:
        gap = abs(heights[i] - h)
        if gap == 0:
            return i
        i += gap // k + 1
    return -1
