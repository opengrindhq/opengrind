def outer_trees(trees):
    pts = sorted(tuple(t) for t in trees)

    def cross(o, a, b):
        return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])

    def chain(points):
        hull = []
        for p in points:
            while len(hull) >= 2:
                prev, last = hull[-2], hull[-1]
                turn = cross(prev, last, p)
                # Only a right (clockwise) turn removes a tree, so trees on a straight side stay.
                if turn >= 0:
                    break
                dropped = hull.pop()  # the line from prev to p passes outside it
            hull.append(p)
        return hull

    lower = chain(pts)
    upper = chain(pts[::-1])
    fence = set(lower) | set(upper)
    return [list(p) for p in fence]
