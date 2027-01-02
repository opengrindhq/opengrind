def possible_to_stamp(grid: list[list[int]], stamp_height: int, stamp_width: int) -> bool:
    m, n = len(grid), len(grid[0])
    covered = [[0] * n for _ in range(m)]
    # Try every place a stamp can go, and mark its cells when none of them is occupied.
    for top in range(m - stamp_height + 1):
        for left in range(n - stamp_width + 1):
            bottom, right = top + stamp_height, left + stamp_width
            taken = 0
            for r in range(top, bottom):
                for c in range(left, right):
                    taken += grid[r][c]
            if taken == 0:
                for r in range(top, bottom):
                    for c in range(left, right):
                        covered[r][c] = 1
    for row in range(m):
        for col in range(n):
            if grid[row][col] == 0 and covered[row][col] == 0:
                return False
    return True
