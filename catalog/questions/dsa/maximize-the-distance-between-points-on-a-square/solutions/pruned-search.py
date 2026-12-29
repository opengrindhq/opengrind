def max_min_distance(side: int, points: list[list[int]], k: int) -> int:
    n = len(points)
    dist = [[abs(a[0] - b[0]) + abs(a[1] - b[1]) for b in points] for a in points]
    best = 0
    chosen: list[int] = []

    def search(start: int, current: float) -> None:
        nonlocal best
        size = len(chosen)
        if size == k:
            best = max(best, current)
            return
        for i in range(start, n):
            if n - i < k - size:
                break  # too few points left to fill the set
            closest = float("inf")
            for j in chosen:
                closest = min(closest, dist[i][j])
            score = min(current, closest)
            if score <= best:
                continue  # more points can't raise this score
            chosen.append(i)
            search(i + 1, score)
            chosen.pop()

    search(0, float("inf"))
    return best
