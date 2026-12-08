def outer_trees(trees):
    # Wrong on purpose: keeps straight-side trees on the lower chain only.
    pts = sorted(tuple(t) for t in trees)

    def cross(o, a, b):
        return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])

    def chain(points, drop_straight):
        hull = []
        for p in points:
            while len(hull) >= 2:
                c = cross(hull[-2], hull[-1], p)
                if c < 0 or (drop_straight and c == 0):
                    hull.pop()
                else:
                    break
            hull.append(p)
        return hull

    fence = set(chain(pts, False)) | set(chain(reversed(pts), True))
    return [list(p) for p in fence]
