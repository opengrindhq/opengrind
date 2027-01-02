def digit_cube_total(matrix: list[list[int]]) -> int:
    # Wrong on purpose: rows and columns are numbered from 1, not from 0.
    total = 0
    found = False
    for i, row in enumerate(matrix, 1):
        for j, value in enumerate(row, 1):
            cubes = 0
            rest = value
            while rest > 0:
                digit = rest % 10
                cube = digit * digit * digit
                cubes += cube
                rest //= 10
            if cubes == value:
                added = i * i + j * j
                total += added
                found = True
    return total if found else -1
