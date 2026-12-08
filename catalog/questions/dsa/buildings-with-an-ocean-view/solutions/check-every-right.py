def ocean_view_buildings(heights):
    result = []
    for i in range(len(heights)):
        if all(heights[j] < heights[i] for j in range(i + 1, len(heights))):
            result.append(i)
    return result
