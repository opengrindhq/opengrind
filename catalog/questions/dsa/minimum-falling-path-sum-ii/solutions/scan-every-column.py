def min_falling_path_sum(grid: list[list[int]]) -> int:
    n = len(grid)
    above = [0] * n
    for row in grid:
        now = []
        for j in range(n):
            cheapest = min((above[k] for k in range(n) if k != j), default=0)
            now.append(row[j] + cheapest)
        above = now
    return min(above)
