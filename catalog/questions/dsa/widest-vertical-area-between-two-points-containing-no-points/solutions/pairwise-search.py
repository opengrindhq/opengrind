def max_width_of_vertical_area(points: list[list[int]]) -> int:
    best = 0
    n = len(points)
    for i in range(n):
        for j in range(n):
            x1, x2 = points[i][0], points[j][0]
            gap = x2 - x1
            if gap <= best:
                continue  # not a strip to the right, or too narrow to win
            inside = point_inside(points, x1, x2)
            empty = inside == -1
            if empty:
                best = gap
    return best


def point_inside(points: list[list[int]], x1: int, x2: int) -> int:
    """The position of a point strictly between x1 and x2, or -1."""
    for k in range(len(points)):
        if x1 < points[k][0] < x2:
            return k
    return -1
