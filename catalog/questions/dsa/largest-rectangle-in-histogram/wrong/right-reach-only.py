def largest_rectangle_area(heights):
    # Wrong on purpose: each bar's rectangle is only extended to the right, never to the left.
    best = 0
    n = len(heights)
    for i in range(n):
        j = i
        while j < n and heights[j] >= heights[i]:
            j += 1
        best = max(best, heights[i] * (j - i))
    return best
