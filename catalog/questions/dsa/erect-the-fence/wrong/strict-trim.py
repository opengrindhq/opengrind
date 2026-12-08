def outer_trees(trees):
    # Wrong on purpose: pops straight turns as well, so trees on a straight side of the fence are lost.
    pts = sorted(tuple(t) for t in trees)

    def cross(o, a, b):
        return (a[0] - o[0]) * (b[1] - o[1]) - (a[1] - o[1]) * (b[0] - o[0])

    def chain(points):
        hull = []
        for p in points:
            while len(hull) >= 2 and cross(hull[-2], hull[-1], p) <= 0:
                hull.pop()
            hull.append(p)
        return hull

    fence = set(chain(pts)) | set(chain(reversed(pts)))
    return [list(p) for p in fence]
