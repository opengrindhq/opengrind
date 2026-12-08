def pour_water(heights: list[int], volume: int, k: int) -> list[int]:
    level = list(heights)
    n = len(heights)
    for _ in range(volume):
        left = i = k
        while i > 0 and heights[i - 1] <= heights[i]:
            i -= 1
            if heights[i] < heights[left]:
                left = i
        right = j = k
        while j < n - 1 and heights[j + 1] <= heights[j]:
            j += 1
            if heights[j] < heights[right]:
                right = j
        if heights[left] < heights[k]:
            spot = left
        elif heights[right] < heights[k]:
            spot = right
        else:
            spot = k
        level[spot] += 1
    return level
