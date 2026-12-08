def max_distance(colors: list[int]) -> int:
    best = 0
    for j in range(1, len(colors)):
        if colors[j] != colors[0]:
            best = max(best, j)
    return best
