def maximum_good(statements: list[list[int]]) -> int:
    # Wrong on purpose: only the good claims of a good person are checked.
    n = len(statements)
    says_good = [0] * n
    for i in range(n):
        for j in range(n):
            if statements[i][j] == 1:
                says_good[i] |= 1 << j
    best = 0
    for group in range(1 << n):
        size = bin(group).count("1")
        if size <= best:
            continue
        ok = True
        for i in range(n):
            if group >> i & 1 and says_good[i] & ~group:
                ok = False
                break
        if ok:
            best = size
    return best
