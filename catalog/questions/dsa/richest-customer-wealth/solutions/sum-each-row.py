def maximum_wealth(accounts: list[list[int]]) -> int:
    best = 0
    for row in accounts:
        total = sum(row)
        best = max(best, total)
    return best
