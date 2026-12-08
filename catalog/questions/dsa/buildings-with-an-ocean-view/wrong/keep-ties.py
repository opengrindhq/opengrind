def ocean_view_buildings(heights):
    result = []
    tallest_right = 0
    for i in range(len(heights) - 1, -1, -1):
        if heights[i] >= tallest_right:
            result.append(i)
            tallest_right = heights[i]
    result.reverse()
    return result
