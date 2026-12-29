def maximum_good(statements: list[list[int]]) -> int:
    n = len(statements)
    # Bit j of says_good[i] is set when person i calls person j good. says_bad works the same way.
    says_good = [0] * n
    says_bad = [0] * n
    for i in range(n):
        for j in range(n):
            if statements[i][j] == 1:
                says_good[i] |= 1 << j
            elif statements[i][j] == 0:
                says_bad[i] |= 1 << j
    best = 0
    for group in range(1 << n):
        size = bin(group).count("1")
        if size <= best:
            continue
        ok = True
        for i in range(n):
            if group >> i & 1:
                # A good person's claims must all hold for this group.
                praised, accused = says_good[i], says_bad[i]
                # Called good but left out of the group, or called bad but let into it.
                left_out, let_in = praised & ~group, accused & group
                if left_out or let_in:
                    ok = False
                    break
        if ok:
            best = size
    return best
