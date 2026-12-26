def find_rotation(mat: list[list[int]], target: list[list[int]]) -> bool:
    # Wrong on purpose: reads each column from the top down, which mirrors the grid instead of turning it.
    n = len(mat)
    current = mat
    for turn in range(4):
        if current == target:
            return True
        mirrored = [[0] * n for _ in range(n)]
        for i in range(n):
            for j in range(n):
                mirrored[i][j] = current[j][i]
        current = mirrored
    return False
