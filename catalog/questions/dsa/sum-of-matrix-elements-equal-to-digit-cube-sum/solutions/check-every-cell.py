def digit_cube_total(matrix: list[list[int]]) -> int:
    total = 0
    found = False
    for i, row in enumerate(matrix):
        for j, value in enumerate(row):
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
