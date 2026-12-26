def count_best_selections(downloads: list[int], games: list[int], capacity: int) -> int:
    # Wrong on purpose: each size counts once, so items of an equal size are lost.
    d = set(downloads)
    g = set(games)
    best = 0
    for x in d:
        if x <= capacity:
            best = max(best, x)
        for y in g:
            if x + y <= capacity:
                best = max(best, x + y)
    for y in g:
        if y <= capacity:
            best = max(best, y)
    count = 0
    for x in d:
        for y in g:
            if x + y == best:
                count += 1
        if x == best:
            count += 1
    for y in g:
        if y == best:
            count += 1
    return count
