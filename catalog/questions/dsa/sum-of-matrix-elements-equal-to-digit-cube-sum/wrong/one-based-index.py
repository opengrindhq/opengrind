def digit_cube_total(matrix: list[list[int]]) -> int:
    # Wrong on purpose: rows and columns are numbered from 1, not from 0.
    total = 0
    found = False
    for i, row in enumerate(matrix, 1):
        for j, value in enumerate(row, 1):
            if sum(int(d) ** 3 for d in str(value)) == value:
                total += i * i + j * j
                found = True
    return total if found else -1
