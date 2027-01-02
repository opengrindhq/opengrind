def count_center_paths(grid: list[list[int]]) -> int:
    n = len(grid)
    mid = n // 2
    paths = [[(0, 0)], [(0, n - 1)], [(n - 1, 0)], [(n - 1, n - 1)]]
    total = 0
    while paths:
        longer = []
        for path in paths:
            r, c = path[-1]
            if r == mid and c == mid:
                total += 1
                continue
            power = grid[r][c]
            if power == 0:
                continue
            for nr, nc in ((r + power, c), (r - power, c), (r, c + power), (r, c - power)):
                if 0 <= nr < n and 0 <= nc < n and (nr, nc) not in path:
                    longer.append(path + [(nr, nc)])
        paths = longer
    return total
