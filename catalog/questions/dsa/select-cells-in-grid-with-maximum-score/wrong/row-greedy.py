def max_score(grid: list[list[int]]) -> int:
    # Wrong on purpose: each row, in order, takes its largest value that no earlier row has taken.
    used = set()
    total = 0
    for row in grid:
        for v in sorted(row, reverse=True):
            if v not in used:
                used.add(v)
                total += v
                break
    return total
