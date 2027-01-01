def count_cells(n: int, q: int) -> int:
    count = 0
    for row in range(1, n + 1):
        column = q - row
        if 1 <= column <= n:
            count += 1
    return count
