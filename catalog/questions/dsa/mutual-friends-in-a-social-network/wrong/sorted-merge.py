def common_friends(friends: list[list[int]], a: int, b: int) -> list[int]:
    # Wrong on purpose: two pointers, as if both friend lists were sorted.
    x, y = friends[a], friends[b]
    i = j = 0
    out = []
    while i < len(x) and j < len(y):
        if x[i] == y[j]:
            out.append(x[i])
            i += 1
            j += 1
        elif x[i] < y[j]:
            i += 1
        else:
            j += 1
    return out
