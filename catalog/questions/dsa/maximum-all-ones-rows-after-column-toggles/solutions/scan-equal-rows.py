def max_full_rows(matrix: list[list[int]], k: int) -> int:
    best = 0
    for row in matrix:
        zeros = row.count(0)
        if zeros <= k and (k - zeros) % 2 == 0:
            same = sum(1 for other in matrix if other == row)
            best = max(best, same)
    return best
