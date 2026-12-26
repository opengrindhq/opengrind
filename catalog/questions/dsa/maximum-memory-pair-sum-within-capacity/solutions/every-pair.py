def count_best_selections(downloads: list[int], games: list[int], capacity: int) -> int:
    # Brute force: try every item alone, then every download with every game.
    best = 0
    for x in downloads:
        if x <= capacity:
            best = max(best, x)
    for y in games:
        if y <= capacity:
            best = max(best, y)
    for x in downloads:
        for y in games:
            total = x + y
            if total <= capacity:
                best = max(best, total)
    count = 0
    for x in downloads:
        if x == best:
            count += 1
    for y in games:
        if y == best:
            count += 1
    for x in downloads:
        for y in games:
            if x + y == best:
                count += 1
    return count
