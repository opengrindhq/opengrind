def max_width_of_vertical_area(points):
    n = len(points)
    best = 0
    for i in range(n):
        x1 = points[i][0]
        for j in range(n):
            x2 = points[j][0]
            if x2 <= x1:
                continue
            gap = x2 - x1
            if gap <= best:
                continue
            empty = True
            for k in range(n):
                xk = points[k][0]
                if x1 < xk < x2:
                    empty = False
                    break
            if empty:
                best = gap
    return best
