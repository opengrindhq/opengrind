def max_product_path(grid: list[list[int]]) -> int:
    m, n = len(grid), len(grid[0])
    best = None

    def walk(r: int, c: int, product: int) -> None:
        nonlocal best
        product *= grid[r][c]
        if r == m - 1 and c == n - 1:
            if best is None or product > best:
                best = product
            return
        if r + 1 < m:
            walk(r + 1, c, product)
        if c + 1 < n:
            walk(r, c + 1, product)

    walk(0, 0, 1)
    return -1 if best < 0 else best % (10**9 + 7)
