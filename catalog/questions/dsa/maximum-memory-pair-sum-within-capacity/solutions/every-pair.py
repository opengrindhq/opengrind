def count_best_selections(downloads: list[int], games: list[int], capacity: int) -> int:
    # Brute force: try every lone item and every download with every game.
    best = 0
    for x in downloads:
        if x <= capacity:
            best = max(best, x)
    for y in games:
        if y <= capacity:
            best = max(best, y)
    for x in downloads:
        for y in games:
            if x + y <= capacity:
                best = max(best, x + y)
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
