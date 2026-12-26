def magical_pattern(n: int) -> list[list[int]]:
    # Wrong on purpose: keeps each cell to a single digit by taking its last digit.
    size = 2 * n - 1
    mid = n - 1
    return [[(min(abs(i - mid), abs(j - mid)) + 1) % 10 for j in range(size)] for i in range(size)]
