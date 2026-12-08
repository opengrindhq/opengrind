def find_first(heights: list[int], k: int, h: int) -> int:
    i = 0
    n = len(heights)
    while i < n:
        gap = abs(heights[i] - h)
        if gap == 0:
            return i
        # Reaching h takes at least ceil(gap / k) steps, so the positions in between can't hold it.
        i += (gap + k - 1) // k
    return -1
