def digit_cube_total(matrix: list[list[int]]) -> int:
    total = 0
    found = False
    for i, row in enumerate(matrix):
        for j, value in enumerate(row):
            if sum(int(d) ** 3 for d in str(value)) == value:
                total += i * i + j * j
                found = True
    return total if found else -1
