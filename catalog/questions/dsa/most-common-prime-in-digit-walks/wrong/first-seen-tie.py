def most_common_prime(mat):
    rows, cols = len(mat), len(mat[0])
    counts = {}
    for r in range(rows):
        for c in range(cols):
            for dr in (-1, 0, 1):
                for dc in (-1, 0, 1):
                    if dr == 0 and dc == 0:
                        continue
                    value, y, x = 0, r, c
                    while 0 <= y < rows and 0 <= x < cols:
                        value = value * 10 + mat[y][x]
                        y += dr
                        x += dc
                        if value > 10 and all(value % d for d in range(2, int(value ** 0.5) + 1)):
                            counts[value] = counts.get(value, 0) + 1
    if not counts:
        return -1
    # Ties go to whichever prime was counted first, because max keeps the first largest value it meets.
    return max(counts, key=lambda p: counts[p])
