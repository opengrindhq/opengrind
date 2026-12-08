def max_sum(grid: list[list[int]], limits: list[int], k: int) -> int:
    # Wrong on purpose: takes the k largest cells overall and never checks the row limits.
    cells = sorted((value for row in grid for value in row), reverse=True)
    return sum(cells[:k])
