from collections import deque


def find_max_value_of_equation(points: list[list[int]], k: int) -> int:
    best = None
    early = []  # early[i] = y - x: what point i adds as the earlier point of a pair
    window = deque()  # indices of points still worth pairing with, early scores falling from front to back
    for j, (xj, yj) in enumerate(points):
        early.append(yj - xj)
        late = yj + xj  # what point j adds as the later point of a pair
        while window and xj - points[window[0]][0] > k:
            expired = window.popleft()  # x only grows, so it is out of reach for good
        if window:
            i = window[0]
            value = early[i] + late
            if best is None or value > best:
                best = value
        while window and early[window[-1]] <= early[j]:
            beaten = window.pop()  # scores no more than point j, and goes out of reach sooner
        window.append(j)
    return best
