def find_rotation(mat: list[list[int]], target: list[list[int]]) -> bool:
    n = len(mat)
    current = mat
    for turn in range(4):
        if current == target:
            return True
        turned = [[0] * n for _ in range(n)]
        for i in range(n):
            for j in range(n):
                # Row i of the turned grid is column i of the old one, read from the bottom up.
                source = n - 1 - j
                turned[i][j] = current[source][i]
        current = turned
    return False
