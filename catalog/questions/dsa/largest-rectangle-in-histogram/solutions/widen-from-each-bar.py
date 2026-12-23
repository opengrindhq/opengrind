def largest_rectangle_area(heights):
    n = len(heights)
    best = 0
    for start in range(n):
        shortest = heights[start]
        for end in range(start, n):
            shortest = min(shortest, heights[end])
            width = end - start + 1
            area = shortest * width
            best = max(best, area)
    return best
