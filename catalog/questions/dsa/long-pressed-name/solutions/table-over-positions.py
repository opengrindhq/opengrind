def is_long_pressed_name(name: str, typed: str) -> bool:
    n, m = len(name), len(typed)
    # ok[i][j]: the first i name letters can give the first j typed letters.
    ok = [[False] * (m + 1) for _ in range(n + 1)]
    ok[0][0] = True
    for i in range(1, n + 1):
        for j in range(1, m + 1):
            letter = typed[j - 1]
            if name[i - 1] == letter:
                first = ok[i - 1][j - 1]  # this letter is the first one from its key press
                held = ok[i][j - 1]  # the key was already down
                can = first or held
                ok[i][j] = can
    return ok[n][m]
