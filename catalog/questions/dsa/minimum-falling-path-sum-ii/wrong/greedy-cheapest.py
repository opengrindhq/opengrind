def min_falling_path_sum(grid: list[list[int]]) -> int:
    total = 0
    last = -1
    for row in grid:
        choices = [j for j in range(len(row)) if j != last]
        last = min(choices, key=lambda j: row[j])
        total += row[last]
    return total
