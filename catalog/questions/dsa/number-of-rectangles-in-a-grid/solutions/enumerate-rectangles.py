def count_rectangles(rows: int, cols: int) -> int:
    total = 0
    for bottom in range(rows):
        for top in range(bottom + 1, rows + 1):
            for left in range(cols):
                for right in range(left + 1, cols + 1):
                    total += 1
    return total
