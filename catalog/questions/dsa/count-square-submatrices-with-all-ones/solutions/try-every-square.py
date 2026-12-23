def count_squares(matrix):
    rows, cols = len(matrix), len(matrix[0])
    total = 0
    for top in range(rows):
        for left in range(cols):
            side = 1
            found = 0
            while top + side <= rows and left + side <= cols:
                block_ok = all(
                    matrix[r][c] == 1
                    for r in range(top, top + side)
                    for c in range(left, left + side)
                )
                if not block_ok:
                    break
                found += 1
                side += 1
            total += found
    return total
