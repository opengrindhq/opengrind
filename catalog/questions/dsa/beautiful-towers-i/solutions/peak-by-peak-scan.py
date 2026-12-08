def maximum_sum_of_heights(heights):
    n = len(heights)
    best = 0
    for peak in range(n):
        total = heights[peak]
        low = heights[peak]
        for j in range(peak - 1, -1, -1):
            low = min(low, heights[j])
            total += low
        low = heights[peak]
        for j in range(peak + 1, n):
            low = min(low, heights[j])
            total += low
        best = max(best, total)
    return best
