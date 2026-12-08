from collections import deque


def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    best = None
    window = deque()  # indices of earlier points, scores (y - x) decreasing from front to back
    for j, (xj, yj) in enumerate(points):
        while window and xj - points[window[0]][0] > k:
            window.popleft()
        if window:
            i = window[0]
            value = (points[i][1] - points[i][0]) + yj + xj
            if best is None or value > best:
                best = value
        score = yj - xj
        # A point scoring no more than this one, and no nearer, can never win again.
        while window and points[window[-1]][1] - points[window[-1]][0] <= score:
            window.pop()
        window.append(j)
    return best
