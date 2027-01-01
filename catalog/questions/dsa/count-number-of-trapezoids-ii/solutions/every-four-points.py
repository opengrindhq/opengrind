def count_trapezoids(points: list[list[int]]) -> int:
    def sides_match(p: int, q: int, r: int, s: int) -> bool:
        # True when segment p-q is parallel to segment r-s and on a different line.
        (px, py), (qx, qy), (rx, ry), (sx, sy) = points[p], points[q], points[r], points[s]
        return (qx - px) * (sy - ry) == (qy - py) * (sx - rx) and (qx - px) * (ry - py) != (qy - py) * (rx - px)

    n = len(points)
    total = 0
    for i in range(n - 3):
        for j in range(i + 1, n - 2):
            for k in range(j + 1, n - 1):
                for m in range(k + 1, n):
                    # Four points split into two pairs in three ways.
                    splits = [(i, j, k, m), (i, k, j, m), (i, m, j, k)]
                    parallel = [split for split in splits if sides_match(*split)]
                    # One parallel split or two, it is still one shape.
                    if parallel:
                        total += 1
    return total
