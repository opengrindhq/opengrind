def find_rotation(mat: list[list[int]], target: list[list[int]]) -> bool:
    # Wrong on purpose: tries one, two and three quarter turns, but never the grid as it is.
    n = len(mat)
    current = mat
    for turn in range(3):
        current = [[current[n - 1 - j][i] for j in range(n)] for i in range(n)]
        if current == target:
            return True
    return False
