def construct2_d_array(original: list[int], m: int, n: int) -> list[list[int]]:
    if len(original) != m * n:
        return []
    grid = []
    for i in range(m):
        start = i * n
        end = start + n
        grid.append(original[start:end])
    return grid
