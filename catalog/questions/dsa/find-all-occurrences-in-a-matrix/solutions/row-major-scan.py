def find_occurrences(matrix: list[list[int]], target: int) -> list[list[int]]:
    result = []
    for r, row in enumerate(matrix):
        for c, value in enumerate(row):
            if value == target:
                result.append([r, c])
    return result
