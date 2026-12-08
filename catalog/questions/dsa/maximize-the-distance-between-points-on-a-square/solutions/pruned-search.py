def max_min_distance(side: int, points: list[list[int]], k: int) -> int:
    n = len(points)
    dist = [[abs(a[0] - b[0]) + abs(a[1] - b[1]) for b in points] for a in points]
    best = 0
    chosen: list[int] = []

    def search(start: int, current: int) -> None:
        nonlocal best
        if len(chosen) == k:
            best = max(best, current)
            return
        for i in range(start, n):
            if n - i < k - len(chosen):
                break
            nxt = current
            for j in chosen:
                nxt = min(nxt, dist[i][j])
            if nxt <= best:
                continue
            chosen.append(i)
            search(i + 1, nxt)
            chosen.pop()

    search(0, 10**18)
    return best
