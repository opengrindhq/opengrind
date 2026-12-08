def maximum_sum_of_heights(heights):
    # Wrong on purpose: the peak is always the tallest tower.
    peak = heights.index(max(heights))
    total = heights[peak]
    low = heights[peak]
    for j in range(peak - 1, -1, -1):
        low = min(low, heights[j])
        total += low
    low = heights[peak]
    for j in range(peak + 1, len(heights)):
        low = min(low, heights[j])
        total += low
    return total
