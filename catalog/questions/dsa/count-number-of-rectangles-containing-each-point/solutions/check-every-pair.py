def count_rectangles(rectangles, points):
    result = []
    for x, y in points:
        count = 0
        for length, height in rectangles:
            if x <= length and y <= height:
                count += 1
        result.append(count)
    return result
