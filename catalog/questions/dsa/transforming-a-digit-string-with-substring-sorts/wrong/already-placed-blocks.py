def is_transformable(s: str, t: str) -> bool:
    # Wrong on purpose: a smaller digit anywhere before this one in s blocks it, even when that
    # digit has already been placed in t.
    pos = [[] for _ in range(10)]
    for i, ch in enumerate(s):
        pos[int(ch)].append(i)
    used = [0] * 10
    for ch in t:
        d = int(ch)
        if used[d] == len(pos[d]):
            return False
        p = pos[d][used[d]]
        for smaller in range(d):
            if pos[smaller] and pos[smaller][0] < p:
                return False
        used[d] += 1
    return True
