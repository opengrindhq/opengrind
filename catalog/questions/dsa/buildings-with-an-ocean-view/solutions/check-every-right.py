def ocean_view_buildings(heights):
    result = []
    for i in range(len(heights)):
        has_view = True
        for j in range(i + 1, len(heights)):
            if heights[j] >= heights[i]:
                has_view = False
                break
        if has_view:
            result.append(i)
    return result
