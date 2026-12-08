def max_distance(colors: list[int]) -> int:
    n = len(colors)
    best = 0
    for i in range(n):
        for j in range(i + 1, n):
            if colors[i] != colors[j]:
                best = max(best, j - i)
    return best
