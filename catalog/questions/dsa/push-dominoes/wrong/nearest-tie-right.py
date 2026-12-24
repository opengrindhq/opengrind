def push_dominoes(dominoes: str) -> str:
    # Wrong on purpose: a standing domino equally near a push on each side falls right.
    n = len(dominoes)
    near_left = [None] * n
    last = None
    for i in range(n):
        if dominoes[i] != ".":
            last = i
        near_left[i] = last
    near_right = [None] * n
    nxt = None
    for i in range(n - 1, -1, -1):
        if dominoes[i] != ".":
            nxt = i
        near_right[i] = nxt
    out = []
    for i in range(n):
        if dominoes[i] != ".":
            out.append(dominoes[i])
            continue
        a, b = near_left[i], near_right[i]
        if a is None and b is None:
            out.append(".")
        elif a is None:
            out.append(dominoes[b])
        elif b is None:
            out.append(dominoes[a])
        else:
            to_left, to_right = i - a, b - i
            if to_left < to_right:
                out.append(dominoes[a])
            elif to_right < to_left:
                out.append(dominoes[b])
            else:
                out.append("R")
    return "".join(out)
