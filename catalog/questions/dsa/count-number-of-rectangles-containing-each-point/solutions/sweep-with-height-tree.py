def count_rectangles(rectangles, points):
    top = 100  # heights are at most 100
    tree = [0] * (top + 1)  # a Fenwick tree: how many added rectangles have each height

    def add(h):
        while h <= top:
            tree[h] += 1
            h += h & -h

    def count_at_most(y):
        total = 0
        while y > 0:
            total += tree[y]
            y -= y & -y
        return total

    # Handle the points from the largest x down. A rectangle joins once its length reaches the point's x.
    by_length = sorted(range(len(rectangles)), key=lambda i: -rectangles[i][0])
    by_x = sorted(range(len(points)), key=lambda j: -points[j][0])
    result = [0] * len(points)
    joined = 0
    k = 0
    for j in by_x:
        x, y = points[j]
        while k < len(by_length) and rectangles[by_length[k]][0] >= x:
            add(rectangles[by_length[k]][1])
            joined += 1
            k += 1
        lower = count_at_most(y - 1)  # joined, but below the point's y
        result[j] = joined - lower
    return result
