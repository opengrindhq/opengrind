def number_of_boomerangs(points):
    def squared(p, q):
        dx, dy = p[0] - q[0], p[1] - q[1]
        return dx * dx + dy * dy

    count = 0
    n = len(points)
    for i in range(n):
        for j in range(n):
            for k in range(n):
                if i != j and i != k and j != k:
                    to_j = squared(points[i], points[j])
                    to_k = squared(points[i], points[k])
                    if to_j == to_k:
                        count += 1
    return count
