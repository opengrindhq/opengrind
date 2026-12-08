def find_rotation(mat: list[list[int]], target: list[list[int]]) -> bool:
    # Wrong on purpose: swaps rows and columns without reversing, which mirrors the grid.
    n = len(mat)
    current = mat
    for _ in range(4):
        if current == target:
            return True
        current = [[current[j][i] for j in range(n)] for i in range(n)]
    return False
