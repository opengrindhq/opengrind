def max_distance(colors: list[int]) -> int:
    n = len(colors)
    best = 0
    for j in range(n - 1, -1, -1):
        if colors[j] != colors[0]:
            gap = j
            best = max(best, gap)
            break
    for i in range(n):
        if colors[i] != colors[n - 1]:
            gap = n - 1 - i
            best = max(best, gap)
            break
    return best
