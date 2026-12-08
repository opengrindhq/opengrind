def number_of_boomerangs(points):
    def squared(a, b):
        return (a[0] - b[0]) ** 2 + (a[1] - b[1]) ** 2

    count = 0
    n = len(points)
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if i != j and i != k and j != k and squared(points[i], points[j]) == squared(points[i], points[k]):
                    count += 1
    return count
