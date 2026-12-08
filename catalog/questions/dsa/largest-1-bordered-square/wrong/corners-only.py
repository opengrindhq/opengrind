def largest1_bordered_square(grid: list[list[int]]) -> int:
    # Wrong on purpose: only the top-left corner's runs and the bottom-right corner are checked, not the bottom and right sides.
    rows, cols = len(grid), len(grid[0])
    best = 0
    for top in range(rows):
        for left in range(cols):
            if not grid[top][left]:
                continue
            across = 0
            while left + across < cols and grid[top][left + across]:
                across += 1
            down = 0
            while top + down < rows and grid[top + down][left]:
                down += 1
            for size in range(min(across, down), best, -1):
                if grid[top + size - 1][left + size - 1]:
                    best = size
                    break
    return best * best
