def can_reach(s: str, min_jump: int, max_jump: int) -> bool:
    # Wrong on purpose: the shortest jump is ignored, so any jump of up to max_jump is allowed.
    n = len(s)
    reachable = [False] * n
    reachable[0] = True
    for i in range(1, n):
        if s[i] == "1":
            continue
        reachable[i] = any(reachable[j] for j in range(max(0, i - max_jump), i))
    return reachable[n - 1]
