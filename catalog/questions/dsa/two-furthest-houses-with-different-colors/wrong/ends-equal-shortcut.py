def max_distance(colors: list[int]) -> int:
    n = len(colors)
    if colors[0] != colors[-1]:
        return n - 1
    return n - 2
