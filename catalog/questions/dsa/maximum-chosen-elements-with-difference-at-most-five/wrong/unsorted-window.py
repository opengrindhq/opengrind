def max_chosen(heights: list[int]) -> int:
    # Wrong on purpose: the window runs over the input in its original order.
    best = 0
    left = 0
    for right in range(len(heights)):
        while heights[right] - heights[left] > 5:
            left += 1
        best = max(best, right - left + 1)
    return best
