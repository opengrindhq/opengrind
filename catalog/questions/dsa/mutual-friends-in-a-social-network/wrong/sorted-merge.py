def common_friends(friends: list[list[int]], a: int, b: int) -> list[int]:
    # Wrong on purpose: walks both friend lists side by side, as if they were sorted.
    x, y = friends[a], friends[b]
    i = j = 0
    out = []
    while i < len(x) and j < len(y):
        p, q = x[i], y[j]
        if p == q:
            out.append(p)
            i += 1
            j += 1
        elif p < q:
            i += 1
        else:
            j += 1
    return out
