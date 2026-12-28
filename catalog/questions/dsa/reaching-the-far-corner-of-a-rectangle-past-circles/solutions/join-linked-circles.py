def can_reach_corner(x_corner, y_corner, circles):
    X, Y = x_corner, y_corner
    m = len(circles)
    top_left, bottom_right = m, m + 1
    parent = list(range(m + 2))

    def root(v):
        while parent[v] != v:
            parent[v] = parent[parent[v]]
            v = parent[v]
        return v

    def join(a, b):
        parent[root(a)] = root(b)

    for i, (x, y, r) in enumerate(circles):
        cx, cy = min(x, X), min(y, Y)
        r2 = r * r
        d_tl = min(x * x + (y - cy) ** 2, (y - Y) ** 2 + (x - cx) ** 2)
        d_br = min(y * y + (x - cx) ** 2, (x - X) ** 2 + (y - cy) ** 2)
        if d_tl <= r2:
            join(i, top_left)
        if d_br <= r2:
            join(i, bottom_right)
    for i in range(m):
        xi, yi, ri = circles[i]
        for j in range(i + 1, m):
            xj, yj, rj = circles[j]
            dx, dy, sr = xi - xj, yi - yj, ri + rj
            apart, reach = dx * dx + dy * dy, sr * sr
            if apart <= reach:
                # (mx / sr, my / sr) is a point in both circles; an overlap outside the rectangle blocks nothing
                mx, my = xi * rj + xj * ri, yi * rj + yj * ri
                if mx < sr * X and my < sr * Y:
                    join(i, j)
    return root(top_left) != root(bottom_right)
