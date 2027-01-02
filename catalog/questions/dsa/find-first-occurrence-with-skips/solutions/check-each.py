def find_first(heights: list[int], k: int, h: int) -> int:
    n = len(heights)
    for i in range(n):
        height = heights[i]
        if height == h:
            return i
    return -1
