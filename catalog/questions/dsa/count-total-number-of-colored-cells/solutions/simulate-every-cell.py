def colored_cells(n: int) -> int:
    blue = {(0, 0)}
    for _ in range(n - 1):
        new_cells = set()
        for r, c in blue:
            for dr, dc in ((1, 0), (-1, 0), (0, 1), (0, -1)):
                cell = (r + dr, c + dc)
                if cell not in blue:
                    new_cells.add(cell)
        blue |= new_cells
    return len(blue)
