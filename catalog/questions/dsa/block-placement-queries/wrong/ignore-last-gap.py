import bisect


def get_results(queries: list[list[int]]) -> list[bool]:
    # Wrong on purpose: the stretch from the last obstacle up to x is never measured.
    obstacles = []
    results = []
    for query in queries:
        if query[0] == 1:
            bisect.insort(obstacles, query[1])
            continue
        x, block = query[1], query[2]
        inside = obstacles[: bisect.bisect_right(obstacles, x)]
        points = [0] + inside
        widest = max((b - a for a, b in zip(points, points[1:])), default=0)
        results.append(widest >= block)
    return results
