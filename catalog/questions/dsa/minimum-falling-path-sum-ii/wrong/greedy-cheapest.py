def min_falling_path_sum(grid: list[list[int]]) -> int:
    # Wrong on purpose: each row takes its cheapest cell outside the column just taken.
    total, pick = 0, -1
    for r, row in enumerate(grid):
        taken = pick
        pick = min((j for j in range(len(row)) if j != taken), key=lambda j: row[j], default=0)
        total += row[pick]
    return total
