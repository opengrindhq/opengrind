def maximum_population(logs: list[list[int]]) -> int:
    best_year, best = 1950, -1
    for year in range(1950, 2051):
        alive = sum(1 for birth, death in logs if birth <= year < death)
        if alive > best:
            best, best_year = alive, year
    return best_year
