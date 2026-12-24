def count_lonely_pixels(picture):
    m, n = len(picture), len(picture[0])
    row_count = [0] * m
    col_count = [0] * n
    # First pass: each black pixel adds one to its row and one to its column.
    for i in range(m):
        for j in range(n):
            if picture[i][j] == "B":
                row_count[i] += 1
                col_count[j] += 1
    # Second pass: a black pixel is lonely when both counts are only itself.
    total = 0
    for i in range(m):
        for j in range(n):
            if picture[i][j] == "B":
                in_row, in_col = row_count[i], col_count[j]
                if in_row == 1 and in_col == 1:
                    total += 1
    return total
