def wave_order(grid: list[list[int]]) -> list[int]:
    out = []
    for i, row in enumerate(grid):
        out.extend(row if i % 2 == 0 else row[::-1])
    return out
