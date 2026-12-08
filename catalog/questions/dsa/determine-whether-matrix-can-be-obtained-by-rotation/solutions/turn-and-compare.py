def find_rotation(mat: list[list[int]], target: list[list[int]]) -> bool:
    n = len(mat)
    current = mat
    for _ in range(4):
        if current == target:
            return True
        current = [[current[n - 1 - j][i] for j in range(n)] for i in range(n)]
    return False
