def max_distance(colors: list[int]) -> int:
    n = len(colors)
    best = 0
    for i in range(n):
        widest = 0
        for j in range(i + 1, n):
            if colors[i] != colors[j]:
                widest = j - i
                best = max(best, widest)
    return best
