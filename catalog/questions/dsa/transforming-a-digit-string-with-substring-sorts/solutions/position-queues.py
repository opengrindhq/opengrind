def is_transformable(s: str, t: str) -> bool:
    # Equal digits keep their order, so the k-th copy of a digit in t comes from the k-th copy in s.
    # A digit can only move left past bigger digits, so an unplaced smaller digit in front blocks it.
    pos = [[] for _ in range(10)]
    for i, digit in enumerate(s):
        pos[int(digit)].append(i)
    used = [0] * 10
    for ch in t:
        d = int(ch)
        if used[d] == len(pos[d]):
            return False
        p = pos[d][used[d]]
        for smaller in range(d):
            if used[smaller] < len(pos[smaller]) and pos[smaller][used[smaller]] < p:
                return False
        used[d] += 1
    return True
