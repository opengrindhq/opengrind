def max_water(heights: list[int]) -> int:
    left, right = 0, len(heights) - 1
    best = 0
    while left < right:
        width = right - left
        level = min(heights[left], heights[right])  # the shorter wall caps the water
        water = width * level
        best = max(best, water)
        # Every tank using the shorter wall with a partner closer in is narrower and no taller.
        if heights[left] <= heights[right]:
            left += 1
        else:
            right -= 1
    return best
