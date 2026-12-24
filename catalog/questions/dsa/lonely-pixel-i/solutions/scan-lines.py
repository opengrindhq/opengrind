def is_lonely(picture, i, j):
    # Look along row i, then down column j, for a black pixel other than this one.
    for c in range(len(picture[0])):
        if c != j and picture[i][c] == "B":
            return False
    for r in range(len(picture)):
        if r != i and picture[r][j] == "B":
            return False
    return True


def count_lonely_pixels(picture):
    m, n = len(picture), len(picture[0])
    total = 0
    for i in range(m):
        for j in range(n):
            if picture[i][j] == "B" and is_lonely(picture, i, j):
                total += 1
    return total
