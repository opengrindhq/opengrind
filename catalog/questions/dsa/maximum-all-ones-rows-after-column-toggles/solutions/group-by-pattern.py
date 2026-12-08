def max_full_rows(matrix: list[list[int]], k: int) -> int:
    counts = {}
    for row in matrix:
        key = tuple(row)
        counts[key] = counts.get(key, 0) + 1
    best = 0
    for key, copies in counts.items():
        zeros = key.count(0)
        if zeros <= k and (k - zeros) % 2 == 0:
            best = max(best, copies)
    return best
