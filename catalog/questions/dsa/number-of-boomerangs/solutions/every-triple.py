def number_of_boomerangs(points):
    count = 0
    n = len(points)
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if i != j and i != k and j != k:
                    to_j = (points[i][0] - points[j][0]) ** 2 + (points[i][1] - points[j][1]) ** 2
                    to_k = (points[i][0] - points[k][0]) ** 2 + (points[i][1] - points[k][1]) ** 2
                    if to_j == to_k:
                        count += 1
    return count
