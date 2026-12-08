def count_lonely_pixels(picture):
    # Wrong on purpose: a black pixel counts when its row or its column is clear of other black pixels, not both.
    m, n = len(picture), len(picture[0])
    row_count = [sum(1 for cell in row if cell == "B") for row in picture]
    col_count = [sum(1 for i in range(m) if picture[i][j] == "B") for j in range(n)]
    total = 0
    for i in range(m):
        for j in range(n):
            if picture[i][j] == "B" and (row_count[i] == 1 or col_count[j] == 1):
                total += 1
    return total
