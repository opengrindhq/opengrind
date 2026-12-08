def sort_pairs(pairs: list[list[int]]) -> list[list[int]]:
    return sorted(pairs, key=lambda p: (p[0] + p[1], -p[0]))
