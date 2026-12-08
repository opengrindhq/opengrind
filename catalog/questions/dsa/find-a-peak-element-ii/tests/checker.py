"""Checks that actual is a valid peak coordinates [r, c] in mat."""


def check(args, expected, actual):
    mat = args["mat"]
    if not isinstance(actual, (list, tuple)) or len(actual) != 2:
        return False
    r, c = actual[0], actual[1]
    m, n = len(mat), len(mat[0])
    if not (0 <= r < m and 0 <= c < n):
        return False
    val = mat[r][c]
    for dr, dc in ((-1, 0), (1, 0), (0, -1), (0, 1)):
        nr, nc = r + dr, c + dc
        if 0 <= nr < m and 0 <= nc < n:
            if mat[nr][nc] >= val:
                return False
    return True
