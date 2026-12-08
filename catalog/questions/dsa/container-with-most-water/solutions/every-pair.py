def max_water(heights: list[int]) -> int:
    best = 0
    n = len(heights)
    for left in range(n):
        for right in range(left + 1, n):
            best = max(best, (right - left) * min(heights[left], heights[right]))
    return best
