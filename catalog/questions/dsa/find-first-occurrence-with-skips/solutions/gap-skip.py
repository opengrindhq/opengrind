def find_first(heights: list[int], k: int, h: int) -> int:
    i = 0
    n = len(heights)
    while i < n:
        height = heights[i]
        gap = abs(height - h)
        if gap == 0:
            return i
        # Closing the gap takes at least this many moves (gap / k, rounded up),
        # so the positions in between can't hold h.
        jump = (gap + k - 1) // k
        i += jump
    return -1
