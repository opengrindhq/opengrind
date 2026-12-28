def max_product_path(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    best = None

    def walk(r: int, c: int, product: int) -> None:
        # product: the numbers on this path so far, multiplied together, this cell counted.
        nonlocal best
        finish = r == m - 1 and c == n - 1
        if finish:
            if best is None or product > best:
                best = product
            return
        if r + 1 < m:
            move = "down"  # The move's name, for the picture.
            walk(r + 1, c, product * grid[r + 1][c])
        if c + 1 < n:
            move = "right"
            walk(r, c + 1, product * grid[r][c + 1])

    walk(0, 0, grid[0][0])
    result = -1 if best < 0 else best % (10**9 + 7)
    return result
