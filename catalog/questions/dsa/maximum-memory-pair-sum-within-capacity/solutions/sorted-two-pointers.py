def count_best_selections(downloads: list[int], games: list[int], capacity: int) -> int:
    d = sorted(downloads)
    g = sorted(games)
    best = 0
    for x in d:
        if x <= capacity:
            best = max(best, x)
    for y in g:
        if y <= capacity:
            best = max(best, y)
    j = len(g) - 1
    for x in d:
        while j >= 0 and x + g[j] > capacity:
            j -= 1
        if j >= 0:
            total = x + g[j]
            best = max(best, total)
    counts = {}
    for y in g:
        counts[y] = counts.get(y, 0) + 1
    count = 0
    for x in d:
        need = best - x
        count += counts.get(need, 0)
        if x == best:
            count += 1
    for y in g:
        if y == best:
            count += 1
    return count
