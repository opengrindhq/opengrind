def delete_greatest_value(grid: list[list[int]]) -> int:
    # Wrong on purpose: counts each row's largest value once, as if the rows lost only one value each.
    return sum(max(row) for row in grid)
