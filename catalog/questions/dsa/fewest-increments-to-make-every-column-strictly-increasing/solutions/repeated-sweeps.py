def minimum_operations(grid: list[list[int]]) -> int:
    cells = [list(line) for line in grid]
    total = 0
    while True:
        raised = 0  # cells this sweep adds 1 to
        for row in range(1, len(cells)):
            for col in range(len(cells[0])):
                if cells[row][col] <= cells[row - 1][col]:
                    cells[row][col] += 1
                    raised += 1
        total += raised
        if raised == 0:
            return total
