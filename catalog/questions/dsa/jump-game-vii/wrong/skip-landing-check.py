def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    # Wrong on purpose: the landing position is never checked to hold a zero.
    n = len(s)
    reachable = [False] * n
    reachable[0] = True
    for i in range(1, n):
        reachable[i] = any(reachable[j] for j in range(max(0, i - max_jump), i - min_jump + 1))
    return reachable[n - 1]
