def find_rotation(mat: list[list[int]], target: list[list[int]]) -> bool:
    # Wrong on purpose: checks the grid as it is and after one quarter turn, and stops there.
    n = len(mat)
    turned = [[mat[n - 1 - j][i] for j in range(n)] for i in range(n)]
    return mat == target or turned == target
