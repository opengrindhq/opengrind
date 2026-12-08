def max_width_of_vertical_area(points):
    best = 0
    for i in range(1, len(points)):
        best = max(best, abs(points[i][0] - points[i - 1][0]))
    return best
