def largest_rectangle_area(heights):
    # Wrong on purpose: each bar's rectangle is only extended to the right, never to the left.
    best = 0
    n = len(heights)
    for i in range(n):
        height = heights[i]
        end = i
        while end + 1 < n and heights[end + 1] >= height:
            end += 1
        width = end - i + 1
        area = height * width
        best = max(best, area)
    return best
