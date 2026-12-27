def k_centers(dist: list[list[int]], k: int) -> int:
    # Wrong on purpose: add the server that looks best next to the ones chosen so far, one at a time.
    n = len(dist)
    chosen = []
    for _ in range(k):
        best_city, best_worst = None, None
        for c in range(n):
            if c in chosen:
                continue
            trial = chosen + [c]
            nearest = [min(dist[city][s] for s in trial) for city in range(n)]
            worst = max(nearest)
            if best_worst is None or worst < best_worst:
                best_city, best_worst = c, worst
        chosen.append(best_city)
    return max(min(dist[city][s] for s in chosen) for city in range(n))
