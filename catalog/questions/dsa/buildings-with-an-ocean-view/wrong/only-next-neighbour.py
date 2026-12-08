def ocean_view_buildings(heights):
    result = []
    for i in range(len(heights)):
        if i == len(heights) - 1 or heights[i] > heights[i + 1]:
            result.append(i)
    return result
