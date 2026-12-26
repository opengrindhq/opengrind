def build_pattern(n: int) -> list[list[int]]:
    # Wrong on purpose: each row is written out as one string of digits, then read back one character at a time.
    size = 2 * n - 1
    grid = []
    for i in range(size):
        text = ""
        for j in range(size):
            steps = min(i, j, size - 1 - i, size - 1 - j)
            text += str(n - steps)
        grid.append([int(c) for c in text])
    return grid
