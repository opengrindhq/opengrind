def fewest_moves(grid: list[list[int]], battery: int, vouchers: int) -> int:
    rows, cols = len(grid), len(grid[0])
    ways = (("up", -1, 0), ("left", 0, -1), ("down", 1, 0), ("right", 0, 1))

    # The fewest moves from here to the customer, or -1 if no route gets there.
    def fly(r, c, charge, spare):
        if r == rows - 1 and c == cols - 1:
            return 0
        best = -1
        if charge == 0:
            return best
        for way, dr, dc in ways:
            nr, nc = r + dr, c + dc
            if nr < 0 or nr >= rows or nc < 0 or nc >= cols or grid[nr][nc] == 1:
                continue
            options = [("land", charge - 1, spare)]
            if grid[nr][nc] == 2 and spare > 0:
                options.append(("swap", battery, spare - 1))
            for act, next_charge, next_spare in options:
                rest = fly(nr, nc, next_charge, next_spare)
                if rest >= 0 and (best < 0 or rest + 1 < best):
                    best = rest + 1
        return best

    fewest = fly(0, 0, battery, vouchers)
    return fewest
