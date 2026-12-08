def count_rectangles(rows: int, cols: int) -> int:
    total = 0
    for top in range(rows):
        for bottom in range(top + 1, rows + 1):
            for left in range(cols):
                for right in range(left + 1, cols + 1):
                    total += 1
    return total
